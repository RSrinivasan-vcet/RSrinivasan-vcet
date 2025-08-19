using UnityEngine;
using Match3.Config;

namespace Match3.Board
{
	public enum SpecialType { None, LineHorizontal, LineVertical, Bomb, ColorBomb }

	[DisallowMultipleComponent]
	public class Tile : MonoBehaviour
	{
		[SerializeField] private SpriteRenderer spriteRenderer;

		public int column { get; private set; }
		public int row { get; private set; }
		public TileDefinition definition { get; private set; }
		public SpecialType specialType { get; private set; } = SpecialType.None;

		public bool isLocked; // Locked until unlocked by adjacent match
		public int crateHealth; // >0 means blocked until destroyed
		public bool hasIce; // one hit to break

		public void Initialize(int col, int r, TileDefinition def)
		{
			column = col;
			row = r;
			SetDefinition(def);
			isLocked = false;
			crateHealth = 0;
			hasIce = false;
			specialType = SpecialType.None;
		}

		public void SetDefinition(TileDefinition def)
		{
			definition = def;
			if (spriteRenderer != null && definition != null)
			{
				spriteRenderer.sprite = definition.sprite;
			}
		}

		public void SetGridPosition(int col, int r)
		{
			column = col;
			row = r;
		}

		public void SetSpecial(SpecialType type)
		{
			specialType = type;
		}

		public Vector3 GetWorldPosition(float cellSize, Vector3 origin)
		{
			return origin + new Vector3(column * cellSize, row * cellSize, 0f);
		}

		public void ApplyBlockerHit()
		{
			if (hasIce)
			{
				hasIce = false;
				return;
			}
			if (crateHealth > 0)
			{
				crateHealth -= 1;
			}
		}
	}
}

