using UnityEngine;

namespace Match3.Config
{
	[CreateAssetMenu(menuName = "Configs/Tile Definition", fileName = "TileDefinition")]
	public class TileDefinition : ScriptableObject
	{
		[Tooltip("Unique identifier used for matching and analytics")] public string id;
		public Sprite sprite;
		[Range(0.0f, 1.0f)] public float spawnWeight = 1.0f;
	}
}

