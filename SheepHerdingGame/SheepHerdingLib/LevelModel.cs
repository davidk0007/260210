using System;

namespace SheepHerdingLib
{
    public class LevelModel
    {
        public int Level { get; private set; }
        public int InitialSheepCount { get; private set; }
        public int TargetCount { get; private set; }
        public int WolfCount { get; private set; }
        public float WolfSpeedMultiplier { get; private set; }

        public LevelModel(int level)
        {
            Level = level;
            CalculateStats();
        }

        private void CalculateStats()
        {
            // Sheep: Level 1 has 2. +1 per level. Max 10.
            InitialSheepCount = Math.Min(10, 1 + Level);

            // Target: 70% of Initial, rounded up.
            TargetCount = (int)Math.Ceiling(InitialSheepCount * 0.7);

            // Wolf: Level 5 starts (1 wolf). Max 5.
            if (Level < 5)
            {
                WolfCount = 0;
                WolfSpeedMultiplier = 1.0f;
            }
            else
            {
                // L5 -> 1. L6 -> 2. ... L9 -> 5.
                int rawWolf = Level - 4;
                WolfCount = Math.Min(5, rawWolf);

                // Speed: If max reached (Level >= 9), Level up increases speed by 0.1.
                // Level 9 is when we have 5 wolves.
                // So Level 10+ gets speed boost.
                if (Level > 9)
                {
                    WolfSpeedMultiplier = 1.0f + (Level - 9) * 0.1f;
                }
                else
                {
                    WolfSpeedMultiplier = 1.0f;
                }
            }
        }
    }
}
