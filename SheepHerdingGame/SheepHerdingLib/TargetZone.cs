using System;
using System.Numerics;

namespace SheepHerdingLib
{
    public class TargetZone
    {
        public Vector2 Position { get; set; } // Top-Left
        public Vector2 Size { get; set; }     // Width, Height

        public bool Contains(Vector2 point)
        {
            return point.X >= Position.X && point.X <= Position.X + Size.X &&
                   point.Y >= Position.Y && point.Y <= Position.Y + Size.Y;
        }

        public static TargetZone GenerateZone(Vector2 screenBounds, int level)
        {
            float screenArea = screenBounds.X * screenBounds.Y;
            float minPct = level <= 10 ? 0.15f : 0.10f;
            float maxPct = level <= 10 ? 0.20f : 0.15f;

            float targetPct = minPct + (float)(Random.Shared.NextDouble() * (maxPct - minPct));
            float targetArea = screenArea * targetPct;

            // Assume square for simplicity, or random aspect ratio?
            // "Random size" implies maybe aspect ratio varies. Let's keep it square or slightly rectangular.
            // Let's make it square for simplicity as side = sqrt(area).
            float side = (float)Math.Sqrt(targetArea);

            float x = (float)(Random.Shared.NextDouble() * (screenBounds.X - side));
            float y = (float)(Random.Shared.NextDouble() * (screenBounds.Y - side));

            return new TargetZone
            {
                Position = new Vector2(x, y),
                Size = new Vector2(side, side)
            };
        }
    }
}
