using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace SheepHerdingLib
{
    public class GameManager
    {
        public int CurrentLevel { get; private set; } = 1;
        public int LiveCount { get; private set; }
        public int DeathCount { get; private set; }
        public int TargetCount => _currentLevelModel?.TargetCount ?? 0;

        public List<Sheep> SheepList { get; private set; } = new List<Sheep>();
        public List<Wolf> WolfList { get; private set; } = new List<Wolf>();
        public TargetZone? Zone { get; private set; }

        public event Action? OnLevelClear;
        public event Action? OnGameOver;

        // Helper for UI to repaint
        public event Action? OnStateChanged;

        private LevelModel? _currentLevelModel;
        private Vector2 _screenBounds;
        private bool _isGameOver;
        private bool _isLevelClear;

        public GameManager(Vector2 screenBounds)
        {
            _screenBounds = screenBounds;
        }

        public void StartGame()
        {
            CurrentLevel = 1;
            LoadLevel(CurrentLevel);
        }

        public void RetryLevel()
        {
            LoadLevel(CurrentLevel);
        }

        public void NextLevel()
        {
            CurrentLevel++;
            LoadLevel(CurrentLevel);
        }

        private void LoadLevel(int level)
        {
            _currentLevelModel = new LevelModel(level);
            _isGameOver = false;
            _isLevelClear = false;
            DeathCount = 0;
            LiveCount = 0;

            Zone = TargetZone.GenerateZone(_screenBounds, level);

            SheepList.Clear();
            for (int i = 0; i < _currentLevelModel.InitialSheepCount; i++)
            {
                var sheep = new Sheep();
                sheep.Position = GetRandomPos(sheep.Size);
                // Ensure not spawned inside zone (optional but good for gameplay)
                int attempts = 0;
                while (Zone.Contains(sheep.Position + new Vector2(sheep.Size/2)) && attempts < 10)
                {
                    sheep.Position = GetRandomPos(sheep.Size);
                    attempts++;
                }
                SheepList.Add(sheep);
            }

            WolfList.Clear();
            for (int i = 0; i < _currentLevelModel.WolfCount; i++)
            {
                var wolf = new Wolf();
                wolf.Speed *= _currentLevelModel.WolfSpeedMultiplier;
                wolf.Position = GetRandomPos(wolf.Size);
                // Ensure not spawned inside zone
                int attempts = 0;
                while (Zone.Contains(wolf.Position + new Vector2(wolf.Size/2)) && attempts < 10)
                {
                    wolf.Position = GetRandomPos(wolf.Size);
                    attempts++;
                }
                WolfList.Add(wolf);
            }

            OnStateChanged?.Invoke();
        }

        private Vector2 GetRandomPos(float size)
        {
             return new Vector2(
                (float)Random.Shared.NextDouble() * (_screenBounds.X - size),
                (float)Random.Shared.NextDouble() * (_screenBounds.Y - size)
            );
        }

        public void Update(float deltaTime)
        {
            if (_isGameOver || _isLevelClear || Zone == null || _currentLevelModel == null) return;

            // Update Sheep
            int currentLive = 0;
            foreach (var sheep in SheepList)
            {
                sheep.Move(deltaTime, _screenBounds, Zone);
                if (sheep.IsCaptured) currentLive++;
            }
            LiveCount = currentLive;

            // Update Wolves
            List<Sheep> toRemove = new List<Sheep>();
            foreach (var wolf in WolfList)
            {
                wolf.Move(deltaTime, _screenBounds, Zone, SheepList);

                // Collision check with sheep
                foreach (var sheep in SheepList)
                {
                    if (wolf.CheckCollision(sheep))
                    {
                        toRemove.Add(sheep);
                    }
                }
            }

            // Remove eaten sheep
            if (toRemove.Count > 0)
            {
                foreach (var s in toRemove.Distinct())
                {
                    if (SheepList.Contains(s))
                    {
                        SheepList.Remove(s);
                        DeathCount++;
                    }
                }
            }

            // Check Win/Loss
            CheckGameStatus();

            OnStateChanged?.Invoke();
        }

        private void CheckGameStatus()
        {
            if (_currentLevelModel == null) return;

            if (LiveCount >= TargetCount)
            {
                _isLevelClear = true;
                OnLevelClear?.Invoke();
            }
            else
            {
                // Loss: DeathCount >= Start * 0.3
                // 30% of InitialSheepCount
                // e.g. 10 sheep -> 3 deaths = lose.
                // 2 sheep -> 0.6 -> 1 death = lose.
                int maxDeath = (int)Math.Ceiling(_currentLevelModel.InitialSheepCount * 0.3);
                if (DeathCount >= maxDeath)
                {
                    _isGameOver = true;
                    OnGameOver?.Invoke();
                }
            }
        }

        public void HandleInput(Vector2 clickPos)
        {
            if (_isGameOver || _isLevelClear) return;

            bool directClick = false;
            // Check direct click
            // Use reverse loop or copy to allow modification if needed (not removing here)
            foreach (var sheep in SheepList)
            {
                Vector2 center = sheep.Position + new Vector2(sheep.Size / 2);
                if (Vector2.Distance(center, clickPos) < sheep.Size) // Click on sheep
                {
                    sheep.OnDirectClick(_screenBounds);
                    directClick = true;
                    // Usually only one click processed?
                    break;
                }
            }

            if (!directClick)
            {
                // Nearby click
                // Radius? Let's say 200 units.
                float interactionRadius = 200f;
                foreach (var sheep in SheepList)
                {
                    Vector2 center = sheep.Position + new Vector2(sheep.Size / 2);
                    if (Vector2.Distance(center, clickPos) < interactionRadius)
                    {
                        sheep.OnNearbyClick(clickPos);
                    }
                }
            }
        }
    }
}
