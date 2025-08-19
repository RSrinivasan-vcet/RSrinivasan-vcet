using UnityEngine;
using Match3.Config;

namespace Match3.Systems
{
	public class LevelGenerator : MonoBehaviour
	{
		[Header("Difficulty Curves")] public AnimationCurve targetScoreCurve = AnimationCurve.Linear(0, 500, 100, 20000);
		public AnimationCurve moveLimitCurve = AnimationCurve.Linear(0, 35, 100, 18);

		public LevelDefinition Generate(int levelIndex, LevelDefinition template)
		{
			LevelDefinition def = ScriptableObject.CreateInstance<LevelDefinition>();
			def.width = template.width;
			def.height = template.height;
			def.baseTiles = template.baseTiles;
			def.extraTiles = template.extraTiles;
			def.targetScore = Mathf.RoundToInt(targetScoreCurve.Evaluate(levelIndex));
			def.moveLimit = Mathf.RoundToInt(moveLimitCurve.Evaluate(levelIndex));
			def.useIce = levelIndex >= 5;
			def.useCrate = levelIndex >= 10;
			def.useLock = levelIndex >= 15;
			def.allowHammer = true;
			def.allowShuffle = true;
			def.allowRowColumnClear = levelIndex >= 3;
			return def;
		}
	}
}

