using C3.Core;
using System;

namespace C3.Game
{
    /// <summary>
    /// Определение попадания нот (судейство)
    /// </summary>
    public class HitJudge
    {
        public HitResult Judge(double timeDelta)
        {
            if (timeDelta <= HitWindows.Marvelios) return HitResult.Marvelios;
            if (timeDelta <= HitWindows.Perfect) return HitResult.Perfect;
            if (timeDelta <= HitWindows.Great) return HitResult.Great;
            if (timeDelta <= HitWindows.Good) return HitResult.Good;
            if (timeDelta <= HitWindows.Bad) return HitResult.Bad;
            if (timeDelta <= HitWindows.Miss) return HitResult.Miss;
            return HitResult.Miss;
        }

        public HitResult? TryJudgeNote(Note note, double currentGameTime)
        {
            if (note.IsHited)
                return null;

            double delta = Math.Abs(currentGameTime - note.HitTime);

            if (delta <= HitWindows.Miss)
                return Judge(delta);

            return null;
        }
    }
}
