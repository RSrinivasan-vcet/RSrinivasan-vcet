using System.Collections.Generic;
using UnityEngine;
using Match3.Board;

namespace Match3.Systems
{
	public class BoosterManager : MonoBehaviour
	{
		[SerializeField] BoardController board;

		public void UseHammer(int x, int y)
		{
			if (InventoryService.Hammer <= 0) return;
			if (board == null || board.grid == null) return;
			var tile = board.grid[x, y];
			if (tile == null) return;
			InventoryService.Hammer -= 1;
			Destroy(tile.gameObject);
			board.grid[x, y] = null;
		}

		public void UseShuffle()
		{
			if (InventoryService.Shuffle <= 0) return;
			InventoryService.Shuffle -= 1;
			StartCoroutine(board.GetType().GetMethod("ShuffleRoutine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
				.Invoke(board, null) as System.Collections.IEnumerator);
		}

		public void UseRowColumn(int x, int y)
		{
			if (InventoryService.RowCol <= 0) return;
			InventoryService.RowCol -= 1;
			HashSet<Tile> toClear = new HashSet<Tile>();
			for (int i = 0; i < board.width; i++) if (board.grid[i, y] != null) toClear.Add(board.grid[i, y]);
			for (int j = 0; j < board.height; j++) if (board.grid[x, j] != null) toClear.Add(board.grid[x, j]);
			foreach (var t in toClear)
			{
				board.grid[t.column, t.row] = null;
				Destroy(t.gameObject);
			}
		}
	}
}

