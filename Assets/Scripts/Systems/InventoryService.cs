using UnityEngine;
using Match3.Services;

namespace Match3.Systems
{
	public static class InventoryService
	{
		const string CoinsKey = "coins";
		const string HammerKey = "booster_hammer";
		const string ShuffleKey = "booster_shuffle";
		const string RowColKey = "booster_rowcol";

		public static int Coins
		{
			get => SaveService.LoadInt(CoinsKey, 0);
			set => SaveService.SaveInt(CoinsKey, Mathf.Max(0, value));
		}

		public static int Hammer { get => SaveService.LoadInt(HammerKey, 0); set => SaveService.SaveInt(HammerKey, Mathf.Max(0, value)); }
		public static int Shuffle { get => SaveService.LoadInt(ShuffleKey, 0); set => SaveService.SaveInt(ShuffleKey, Mathf.Max(0, value)); }
		public static int RowCol { get => SaveService.LoadInt(RowColKey, 0); set => SaveService.SaveInt(RowColKey, Mathf.Max(0, value)); }
	}
}

