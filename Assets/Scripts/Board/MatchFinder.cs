using System.Collections.Generic;
using UnityEngine;
using Match3.Config;

namespace Match3.Board
{
	public struct Match
	{
		public List<Tile> tiles;
		public bool isLine;
		public bool isTOrL;
		public int length;

		public Match(List<Tile> tiles, bool isLine, bool isTOrL)
		{
			this.tiles = tiles;
			this.isLine = isLine;
			this.isTOrL = isTOrL;
			this.length = tiles != null ? tiles.Count : 0;
		}
	}

	public static class MatchFinder
	{
		public static List<Match> FindAllMatches(Tile[,] grid)
		{
			List<Match> matches = new List<Match>();
			int width = grid.GetLength(0);
			int height = grid.GetLength(1);

			// Horizontal matches
			for (int y = 0; y < height; y++)
			{
				int x = 0;
				while (x < width - 2)
				{
					Tile a = grid[x, y];
					if (a == null) { x++; continue; }
					int run = 1;
					for (int i = x + 1; i < width; i++)
					{
						Tile b = grid[i, y];
						if (b != null && b.definition == a.definition)
						{
							run++;
						}
						else break;
					}
					if (run >= 3)
					{
						List<Tile> runTiles = new List<Tile>();
						for (int i = 0; i < run; i++) runTiles.Add(grid[x + i, y]);
						bool isTOrL = HasPerpendicularAdjacency(grid, x, y, run, true);
						matches.Add(new Match(runTiles, true, isTOrL));
						x += run;
					}
					else x++;
				}
			}

			// Vertical matches
			for (int x = 0; x < width; x++)
			{
				int y = 0;
				while (y < height - 2)
				{
					Tile a = grid[x, y];
					if (a == null) { y++; continue; }
					int run = 1;
					for (int j = y + 1; j < height; j++)
					{
						Tile b = grid[x, j];
						if (b != null && b.definition == a.definition) run++;
						else break;
					}
					if (run >= 3)
					{
						List<Tile> runTiles = new List<Tile>();
						for (int j = 0; j < run; j++) runTiles.Add(grid[x, y + j]);
						bool isTOrL = HasPerpendicularAdjacency(grid, x, y, run, false);
						matches.Add(new Match(runTiles, true, isTOrL));
						y += run;
					}
					else y++;
				}
			}

			return MergeOverlaps(matches);
		}

		static bool HasPerpendicularAdjacency(Tile[,] grid, int x, int y, int run, bool horizontal)
		{
			// Detect L/T by checking if any tile in the run has 2+ same-color tiles in perpendicular direction
			int width = grid.GetLength(0);
			int height = grid.GetLength(1);
			for (int i = 0; i < run; i++)
			{
				int cx = horizontal ? x + i : x;
				int cy = horizontal ? y : y + i;
				Tile center = grid[cx, cy];
				if (center == null) continue;
				int countUp = 0, countDown = 0, countLeft = 0, countRight = 0;
				// vertical arms
				for (int dy = cy - 1; dy >= 0; dy--)
				{
					Tile t = grid[cx, dy];
					if (t != null && t.definition == center.definition) countUp++; else break;
				}
				for (int dy = cy + 1; dy < height; dy++)
				{
					Tile t = grid[cx, dy];
					if (t != null && t.definition == center.definition) countDown++; else break;
				}
				// horizontal arms
				for (int dx = cx - 1; dx >= 0; dx--)
				{
					Tile t = grid[dx, cy];
					if (t != null && t.definition == center.definition) countLeft++; else break;
				}
				for (int dx = cx + 1; dx < width; dx++)
				{
					Tile t = grid[dx, cy];
					if (t != null && t.definition == center.definition) countRight++; else break;
				}
				bool verticalThree = (countUp + countDown) >= 2;
				bool horizontalThree = (countLeft + countRight) >= 2;
				if (verticalThree || horizontalThree) return true;
			}
			return false;
		}

		static List<Match> MergeOverlaps(List<Match> matches)
		{
			// Simple merge: if matches share any tile, merge into a single match
			List<Match> merged = new List<Match>();
			foreach (var m in matches)
			{
				bool mergedFlag = false;
				for (int i = 0; i < merged.Count; i++)
				{
					if (SharesAny(merged[i].tiles, m.tiles))
					{
						HashSet<Tile> set = new HashSet<Tile>(merged[i].tiles);
						foreach (var t in m.tiles) set.Add(t);
						bool tOrL = merged[i].isTOrL || m.isTOrL;
						merged[i] = new Match(new List<Tile>(set), merged[i].isLine || m.isLine, tOrL);
						mergedFlag = true;
						break;
					}
				}
				if (!mergedFlag) merged.Add(m);
			}
			return merged;
		}

		static bool SharesAny(List<Tile> a, List<Tile> b)
		{
			for (int i = 0; i < a.Count; i++)
				for (int j = 0; j < b.Count; j++)
					if (a[i] == b[j]) return true;
			return false;
		}

		public static bool HasAnyValidMove(Tile[,] grid)
		{
			int width = grid.GetLength(0);
			int height = grid.GetLength(1);
			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					Tile a = grid[x, y];
					if (a == null) continue;
					// check right swap
					if (x + 1 < width)
					{
						Tile b = grid[x + 1, y];
						if (b != null && WouldCreateMatch(grid, x, y, x + 1, y)) return true;
					}
					// check up swap
					if (y + 1 < height)
					{
						Tile b = grid[x, y + 1];
						if (b != null && WouldCreateMatch(grid, x, y, x, y + 1)) return true;
					}
				}
			}
			return false;
		}

		public static bool WouldCreateMatch(Tile[,] grid, int ax, int ay, int bx, int by)
		{
			Swap(grid, ax, ay, bx, by);
			bool result = FindAllMatches(grid).Count > 0;
			Swap(grid, ax, ay, bx, by);
			return result;
		}

		public static void Swap(Tile[,] grid, int ax, int ay, int bx, int by)
		{
			Tile tmp = grid[ax, ay];
			grid[ax, ay] = grid[bx, by];
			grid[bx, by] = tmp;
			if (grid[ax, ay] != null) grid[ax, ay].SetGridPosition(ax, ay);
			if (grid[bx, by] != null) grid[bx, by].SetGridPosition(bx, by);
		}
	}
}

