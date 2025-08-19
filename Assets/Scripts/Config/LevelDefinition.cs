using System.Collections.Generic;
using UnityEngine;

namespace Match3.Config
{
	public enum BlockerType { None, Ice, Crate, Lock }

	[CreateAssetMenu(menuName = "Configs/Level Definition", fileName = "LevelDefinition")]
	public class LevelDefinition : ScriptableObject
	{
		[Header("Grid")]
		public int width = 8;
		public int height = 8;

		[Header("Goals")]
		public int moveLimit = 30;
		public int targetScore = 1000;

		[Header("Tiles")]
		public List<TileDefinition> baseTiles = new List<TileDefinition>();
		[Range(0, 6)] public int additionalTileTypes = 0;

		[Header("Blockers")]
		public bool useIce = false;
		public bool useCrate = false;
		public bool useLock = false;

		[Header("Booster Rules")]
		public bool allowHammer = true;
		public bool allowShuffle = true;
		public bool allowRowColumnClear = true;

		[Header("Spawn Weights Overrides (optional)")]
		public List<TileDefinition> extraTiles = new List<TileDefinition>();
	}
}

