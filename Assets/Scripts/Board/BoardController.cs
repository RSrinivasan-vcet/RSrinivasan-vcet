using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Match3.Config;
using Match3.Systems;

namespace Match3.Board
{
	public enum BoardState { Idle, Swapping, Resolving, Refilling, Shuffling }

	public class BoardController : MonoBehaviour
	{
		[Header("Config")]
		public LevelDefinition levelDefinition;
		public float cellSize = 1.0f;
		public Vector3 origin = Vector3.zero;
		public Tile tilePrefab;

		[Header("Gameplay")] public BoardState state = BoardState.Idle;
		public Tile[,] grid;
		public int width;
		public int height;

		GameSession gameSession;
		Camera mainCamera;
		Tile selectedTile;

		void Awake()
		{
			mainCamera = Camera.main;
			gameSession = FindObjectOfType<GameSession>();
		}

		void Start()
		{
			if (levelDefinition == null)
			{
				Debug.LogError("LevelDefinition is not assigned.");
				return;
			}
			width = Mathf.Max(3, levelDefinition.width);
			height = Mathf.Max(3, levelDefinition.height);
			grid = new Tile[width, height];
			BuildBoard();
		}

		void Update()
		{
			if (state != BoardState.Idle) return;
			if (Input.GetMouseButtonDown(0))
			{
				Vector3 world = mainCamera.ScreenToWorldPoint(Input.mousePosition);
				int x, y;
				if (TryGetCellFromWorld(world, out x, out y))
				{
					OnTileTapped(grid[x, y]);
				}
			}
		}

		bool TryGetCellFromWorld(Vector3 world, out int x, out int y)
		{
			x = Mathf.RoundToInt((world.x - origin.x) / cellSize);
			y = Mathf.RoundToInt((world.y - origin.y) / cellSize);
			if (x >= 0 && x < width && y >= 0 && y < height) return true;
			return false;
		}

		void OnTileTapped(Tile tile)
		{
			if (tile == null || tile.isLocked) return;
			if (selectedTile == null)
			{
				selectedTile = tile;
				return;
			}
			// If adjacent, attempt swap
			if (AreAdjacent(selectedTile, tile))
			{
				StartCoroutine(TrySwap(selectedTile, tile));
			}
			selectedTile = tile;
		}

		bool AreAdjacent(Tile a, Tile b)
		{
			int dx = Mathf.Abs(a.column - b.column);
			int dy = Mathf.Abs(a.row - b.row);
			return (dx + dy) == 1;
		}

		void BuildBoard()
		{
			List<TileDefinition> spawnSet = new List<TileDefinition>(levelDefinition.baseTiles);
			spawnSet.AddRange(levelDefinition.extraTiles);
			if (spawnSet.Count < 3)
			{
				Debug.LogWarning("Need at least 3 tile types for match-3. Add more TileDefinitions to LevelDefinition.");
			}

			// Fill board avoiding initial matches
			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					TileDefinition def = GetRandomDefinitionAvoidingMatches(spawnSet, x, y);
					Tile t = Instantiate(tilePrefab, transform);
					t.Initialize(x, y, def);
					t.transform.position = t.GetWorldPosition(cellSize, origin);
					grid[x, y] = t;
				}
			}

			// Ensure at least one valid move; if not, reshuffle
			if (!MatchFinder.HasAnyValidMove(grid))
			{
				StartCoroutine(ShuffleRoutine());
			}
		}

		TileDefinition GetRandomDefinition(List<TileDefinition> spawnSet)
		{
			float total = 0f;
			for (int i = 0; i < spawnSet.Count; i++) total += Mathf.Max(0.0001f, spawnSet[i].spawnWeight);
			float r = Random.value * total;
			float acc = 0f;
			for (int i = 0; i < spawnSet.Count; i++)
			{
				acc += Mathf.Max(0.0001f, spawnSet[i].spawnWeight);
				if (r <= acc) return spawnSet[i];
			}
			return spawnSet[spawnSet.Count - 1];
		}

		TileDefinition GetRandomDefinitionAvoidingMatches(List<TileDefinition> spawnSet, int x, int y)
		{
			for (int attempt = 0; attempt < 20; attempt++)
			{
				TileDefinition def = GetRandomDefinition(spawnSet);
				// Avoid making a horizontal or vertical run of 3+ at spawn
				bool wouldMatch = false;
				if (x >= 2)
				{
					Tile t1 = grid[x - 1, y];
					Tile t2 = grid[x - 2, y];
					if (t1 != null && t2 != null && t1.definition == def && t2.definition == def) wouldMatch = true;
				}
				if (y >= 2)
				{
					Tile t1 = grid[x, y - 1];
					Tile t2 = grid[x, y - 2];
					if (t1 != null && t2 != null && t1.definition == def && t2.definition == def) wouldMatch = true;
				}
				if (!wouldMatch) return def;
			}
			return GetRandomDefinition(spawnSet);
		}

		IEnumerator TrySwap(Tile a, Tile b)
		{
			state = BoardState.Swapping;
			// Visual swap could be animated; here we snap
			MatchFinder.Swap(grid, a.column, a.row, b.column, b.row);
			UpdateTileWorldPositions();

			yield return null;

			// Check special activation on swap
			var specialClear = GetTilesClearedBySpecialSwap(a, b);
			List<Match> matches = specialClear != null && specialClear.Count > 0
				? new List<Match> { new Match(specialClear, true, false) }
				: MatchFinder.FindAllMatches(grid);
			if (matches.Count == 0)
			{
				// invalid move, swap back
				MatchFinder.Swap(grid, a.column, a.row, b.column, b.row);
				UpdateTileWorldPositions();
				state = BoardState.Idle;
				yield break;
			}

			if (gameSession != null) gameSession.UseMove();
			yield return StartCoroutine(ResolveMatchesRoutine(matches));
			state = BoardState.Idle;
		}

		IEnumerator ResolveMatchesRoutine(List<Match> initial)
		{
			state = BoardState.Resolving;
			int cascade = 0;
			List<Match> matches = initial;

			while (matches.Count > 0)
			{
				// Clear matches
				int cleared = 0;
				foreach (var m in matches)
				{
					ClearMatchWithSpecialCreation(m, ref cleared);
				}
				if (gameSession != null) gameSession.AddScore(cleared, cascade);

				// Gravity
				for (int x = 0; x < width; x++)
				{
					int writeY = 0;
					for (int y = 0; y < height; y++)
					{
						if (grid[x, y] != null)
						{
							if (writeY != y)
							{
								grid[x, writeY] = grid[x, y];
								grid[x, y] = null;
								grid[x, writeY].SetGridPosition(x, writeY);
							}
							writeY++;
						}
					}
					// Fill from top
					for (int y = writeY; y < height; y++) grid[x, y] = null;
				}
				UpdateTileWorldPositions();

				// Refill
				for (int x = 0; x < width; x++)
				{
					for (int y = 0; y < height; y++)
					{
						if (grid[x, y] == null)
						{
							TileDefinition def = GetRandomDefinition(levelDefinition.baseTiles);
							Tile t = Instantiate(tilePrefab, transform);
							t.Initialize(x, y, def);
							t.transform.position = t.GetWorldPosition(cellSize, origin);
							grid[x, y] = t;
						}
					}
				}
				UpdateTileWorldPositions();

				// Find new matches caused by gravity
				matches = MatchFinder.FindAllMatches(grid);
				cascade++;
			}

			// After cascades, ensure valid move exists, else shuffle
			if (!MatchFinder.HasAnyValidMove(grid))
			{
				yield return StartCoroutine(ShuffleRoutine());
			}
		}

		void ClearMatchWithSpecialCreation(Match m, ref int cleared)
		{
			if (m.tiles == null || m.tiles.Count == 0) return;
			// Determine if we should create a special on one tile
			SpecialType special = SpecialType.None;
			if (m.length >= 5) special = SpecialType.ColorBomb;
			else if (m.isTOrL) special = SpecialType.Bomb;
			else if (m.length == 4)
			{
				bool sameRow = AreAllSameRow(m.tiles);
				special = sameRow ? SpecialType.LineHorizontal : SpecialType.LineVertical;
			}

			Tile pivot = m.tiles[0];
			HashSet<Tile> toClear = new HashSet<Tile>(m.tiles);
			if (special != SpecialType.None && pivot != null)
			{
				toClear.Remove(pivot);
				pivot.SetSpecial(special);
			}

			foreach (var tile in toClear)
			{
				if (tile == null) continue;
				int x = tile.column; int y = tile.row;
				// Apply blocker hits before clear
				tile.ApplyBlockerHit();
				Destroy(tile.gameObject);
				grid[x, y] = null;
				cleared++;
			}
		}

		bool AreAllSameRow(List<Tile> tiles)
		{
			int rowVal = tiles[0].row;
			for (int i = 1; i < tiles.Count; i++) if (tiles[i].row != rowVal) return false;
			return true;
		}

		List<Tile> GetTilesClearedBySpecialSwap(Tile a, Tile b)
		{
			HashSet<Tile> result = new HashSet<Tile>();
			ApplySpecialEffect(a, b, result);
			ApplySpecialEffect(b, a, result);
			return new List<Tile>(result);
		}

		void ApplySpecialEffect(Tile actor, Tile partner, HashSet<Tile> result)
		{
			if (actor == null) return;
			switch (actor.specialType)
			{
				case SpecialType.LineHorizontal:
					for (int x = 0; x < width; x++) if (grid[x, actor.row] != null) result.Add(grid[x, actor.row]);
					break;
				case SpecialType.LineVertical:
					for (int y = 0; y < height; y++) if (grid[actor.column, y] != null) result.Add(grid[actor.column, y]);
					break;
				case SpecialType.Bomb:
					for (int dx = -1; dx <= 1; dx++)
						for (int dy = -1; dy <= 1; dy++)
						{
							int cx = actor.column + dx;
							int cy = actor.row + dy;
							if (cx >= 0 && cx < width && cy >= 0 && cy < height && grid[cx, cy] != null)
								result.Add(grid[cx, cy]);
						}
					break;
				case SpecialType.ColorBomb:
					// If partner has a definition, clear all of that definition; otherwise clear all
					TileDefinition color = partner != null ? partner.definition : null;
					for (int x = 0; x < width; x++)
						for (int y = 0; y < height; y++)
						{
							Tile t = grid[x, y];
							if (t == null) continue;
							if (color == null || t.definition == color) result.Add(t);
						}
					break;
			}
			if (actor.specialType != SpecialType.None) result.Add(actor);
		}

		IEnumerator ShuffleRoutine()
		{
			state = BoardState.Shuffling;
			List<Tile> tiles = new List<Tile>();
			for (int x = 0; x < width; x++)
				for (int y = 0; y < height; y++)
					if (grid[x, y] != null) tiles.Add(grid[x, y]);

			for (int attempt = 0; attempt < 20; attempt++)
			{
				ShuffleList(tiles);
				int index = 0;
				for (int x = 0; x < width; x++)
				{
					for (int y = 0; y < height; y++)
					{
						grid[x, y] = tiles[index++];
						grid[x, y].SetGridPosition(x, y);
					}
				}
				UpdateTileWorldPositions();
				if (MatchFinder.FindAllMatches(grid).Count == 0 && MatchFinder.HasAnyValidMove(grid)) break;
			}

			state = BoardState.Idle;
			yield return null;
		}

		void ShuffleList<T>(List<T> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				int j = Random.Range(i, list.Count);
				T tmp = list[i];
				list[i] = list[j];
				list[j] = tmp;
			}
		}

		void UpdateTileWorldPositions()
		{
			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					Tile t = grid[x, y];
					if (t != null)
					{
						t.transform.position = t.GetWorldPosition(cellSize, origin);
					}
				}
			}
		}
	}
}

