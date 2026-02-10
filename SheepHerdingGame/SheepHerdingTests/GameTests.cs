using System;
using System.Linq;
using System.Numerics;
using SheepHerdingLib;
using Xunit;

namespace SheepHerdingTests
{
    public class GameTests
    {
        private Vector2 _screenBounds = new Vector2(800, 600);

        [Fact]
        public void Test_Level1_Initialization()
        {
            var gm = new GameManager(_screenBounds);
            gm.StartGame();

            Assert.Equal(1, gm.CurrentLevel);
            Assert.Equal(2, gm.SheepList.Count); // Level 1 -> 2 sheep
            Assert.Equal(0, gm.WolfList.Count);  // Level 1 -> 0 wolves
            Assert.Equal(2, gm.TargetCount);     // ceil(2 * 0.7) = 2
        }

        [Fact]
        public void Test_Level5_Initialization()
        {
            var gm = new GameManager(_screenBounds);
            gm.StartGame();
            for(int i=0; i<4; i++) gm.NextLevel(); // Reach Level 5

            Assert.Equal(5, gm.CurrentLevel);
            Assert.Equal(6, gm.SheepList.Count); // 2 + 4 = 6 sheep
            Assert.Equal(1, gm.WolfList.Count);  // 1 wolf
        }

        [Fact]
        public void Test_Sheep_Move()
        {
            var sheep = new Sheep();
            sheep.Position = new Vector2(400, 300);
            Vector2 initialPos = sheep.Position;

            // Move without zone for test
            sheep.Move(1.0f, _screenBounds);

            Assert.NotEqual(initialPos, sheep.Position);
        }

        [Fact]
        public void Test_Capture()
        {
            var zone = new TargetZone { Position = new Vector2(0, 0), Size = new Vector2(100, 100) };
            var sheep = new Sheep();
            sheep.Position = new Vector2(50, 50); // Inside zone

            sheep.CheckState(zone);

            Assert.True(sheep.IsCaptured);

            sheep.Position = new Vector2(200, 200); // Outside
            sheep.CheckState(zone);
            Assert.False(sheep.IsCaptured);
        }

        [Fact]
        public void Test_WinCondition()
        {
            var gm = new GameManager(_screenBounds);
            gm.StartGame();
            // L1: Target 2.

            bool won = false;
            gm.OnLevelClear += () => won = true;

            // Move all sheep to zone
            foreach(var s in gm.SheepList)
            {
                // Force position to zone center.
                // Note: Zone is not null after StartGame
                s.Position = gm.Zone!.Position + new Vector2(10, 10);
            }

            gm.Update(0.1f); // Trigger check

            Assert.True(won);
            Assert.Equal(2, gm.LiveCount);
        }

        [Fact]
        public void Test_LossCondition()
        {
            // Level 5: 6 sheep. Loss if Death >= ceil(6*0.3)=2.
            var gm = new GameManager(_screenBounds);
            gm.StartGame();
            for(int i=0; i<4; i++) gm.NextLevel();

            bool lost = false;
            gm.OnGameOver += () => lost = true;

            Assert.True(gm.WolfList.Count > 0);

            var wolf = gm.WolfList.First();
            var sheep1 = gm.SheepList[0];
            var sheep2 = gm.SheepList[1];

            // Force collision
            wolf.Position = sheep1.Position;
            gm.Update(0.1f);

            // Should have eaten sheep1
            Assert.Equal(1, gm.DeathCount);
            Assert.False(lost); // 1 < 2

            // Reposition wolf to sheep2
            // Note: Sheep2 might have moved slightly in Update, so get pos again
            wolf.Position = sheep2.Position;
            gm.Update(0.1f);

            Assert.Equal(2, gm.DeathCount);
            Assert.True(lost); // 2 >= 2
        }
    }
}
