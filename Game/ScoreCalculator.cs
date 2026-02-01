using C3.Core;

namespace C3.Game
{
    /// <summary>
    /// Вычисление очков и мер точности
    /// </summary>
    public class ScoreCalculator
    {
        public static int GetScoreValue(HitResult result) => result switch
        {
            HitResult.Marvelios => GameConstants.MarveliosScore,
            HitResult.Perfect => GameConstants.PerfectScore,
            HitResult.Great => GameConstants.GreatScore,
            HitResult.Good => GameConstants.GoodScore,
            HitResult.Bad => GameConstants.BadScore,
            HitResult.Miss => GameConstants.MissScore,
            _ => 0
        };

        public static float GetAccuracyWeight(HitResult result) => result switch
        {
            HitResult.Marvelios => GameConstants.MarveliosAccWeight,
            HitResult.Perfect => GameConstants.PerfectAccWeight,
            HitResult.Great => GameConstants.GreatAccWeight,
            HitResult.Good => GameConstants.GoodAccWeight,
            HitResult.Bad => GameConstants.BadAccWeight,
            HitResult.Miss => GameConstants.MissAccWeight,
            _ => 0f
        };

        public static int GetLifeDelta(HitResult result) => result switch
        {
            HitResult.Marvelios => GameConstants.MarveliosLifeDelta,
            HitResult.Perfect => GameConstants.PerfectLifeDelta,
            HitResult.Great => GameConstants.GreatLifeDelta,
            HitResult.Good => GameConstants.GoodLifeDelta,
            HitResult.Bad => GameConstants.BadLifeDelta,
            HitResult.Miss => GameConstants.MissLifeDelta,
            _ => 0
        };
    }
}
