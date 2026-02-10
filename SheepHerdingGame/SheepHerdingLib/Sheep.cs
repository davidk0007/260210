using System;
using System.Numerics;

namespace SheepHerdingLib
{
    public class Sheep : BaseEntity
    {
        public bool IsCaptured { get; private set; }

        private float _boostTimer = 0f;
        private Vector2 _moveDirection;
        private float _changeDirTimer = 0f;

        // RunAway state
        private bool _isRunningAway;
        private Vector2 _runAwayDir;

        public Sheep()
        {
            // Initialize random direction
            _moveDirection = GetRandomDirection();
            Speed = 100f; // Default speed, can be overridden
        }

        public void OnDirectClick(Vector2 bounds)
        {
            // Teleport to random position
            Position = new Vector2(
                (float)Random.Shared.NextDouble() * (bounds.X - Size),
                (float)Random.Shared.NextDouble() * (bounds.Y - Size)
            );

            // Speed 2x for 1s
            StartBoost();
            _isRunningAway = false; // Reset run away if teleported
        }

        public void OnNearbyClick(Vector2 clickPos)
        {
            // Run away from click
            if (Vector2.Distance(Position, clickPos) > 0.1f)
            {
                _runAwayDir = Vector2.Normalize(Position - clickPos);
            }
            else
            {
                _runAwayDir = GetRandomDirection();
            }
            _isRunningAway = true;
            StartBoost();
        }

        private void StartBoost()
        {
            _boostTimer = 1.0f;
        }

        public void CheckState(TargetZone zone)
        {
            // Check if center is in zone
            Vector2 center = Position + new Vector2(Size / 2, Size / 2);
            if (zone.Contains(center))
            {
                IsCaptured = true;
            }
            // Once captured, can it leave? "Area internal random move". Usually yes, it stays inside.
            // If it wanders out, does it lose captured status? "LiveCount = number of sheep in zone".
            // So IsCaptured is dynamic based on current position.
            else
            {
                IsCaptured = false;
            }
        }

        public override void Move(float deltaTime, Vector2 bounds)
        {
            // Fallback if called without zone
             Position += _moveDirection * Speed * deltaTime;
             KeepInBounds(bounds);
        }

        public void Move(float deltaTime, Vector2 bounds, TargetZone zone)
        {
            CheckState(zone);

            float currentSpeed = Speed;
            if (_boostTimer > 0)
            {
                currentSpeed *= 2f;
                _boostTimer -= deltaTime;
                if (_boostTimer <= 0) _isRunningAway = false;
            }

            if (_isRunningAway && _boostTimer > 0)
            {
                Velocity = _runAwayDir * currentSpeed;
            }
            else
            {
                MoveRandomly(deltaTime);
                Velocity = _moveDirection * currentSpeed;
            }

            Vector2 nextPos = Position + Velocity * deltaTime;

            // Boundary Logic
            if (IsCaptured)
            {
                // Stay inside TargetZone
                // If nextPos is outside zone, reflect or clamp?
                // "Area internal random move".
                // We'll clamp to Zone.
                nextPos = ClampToRect(nextPos, zone.Position, zone.Size);

                // If we hit wall, change direction
                if (nextPos.X == zone.Position.X || nextPos.X == zone.Position.X + zone.Size.X - Size) _moveDirection.X *= -1;
                if (nextPos.Y == zone.Position.Y || nextPos.Y == zone.Position.Y + zone.Size.Y - Size) _moveDirection.Y *= -1;
            }
            else
            {
                // Stay inside Screen
                nextPos = ClampToRect(nextPos, Vector2.Zero, bounds);

                // Bounce off screen edges
                if (nextPos.X <= 0 || nextPos.X >= bounds.X - Size) _moveDirection.X *= -1;
                if (nextPos.Y <= 0 || nextPos.Y >= bounds.Y - Size) _moveDirection.Y *= -1;
            }

            Position = nextPos;
        }

        private void MoveRandomly(float deltaTime)
        {
            _changeDirTimer -= deltaTime;
            if (_changeDirTimer <= 0)
            {
                _moveDirection = GetRandomDirection();
                _changeDirTimer = (float)Random.Shared.NextDouble() * 2.0f + 0.5f; // Change every 0.5 - 2.5s
            }
        }

        private Vector2 GetRandomDirection()
        {
            float angle = (float)Random.Shared.NextDouble() * 2f * (float)Math.PI;
            return new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        }

        private void KeepInBounds(Vector2 bounds)
        {
             Position = ClampToRect(Position, Vector2.Zero, bounds);
        }

        private Vector2 ClampToRect(Vector2 pos, Vector2 rectPos, Vector2 rectSize)
        {
            float x = Math.Clamp(pos.X, rectPos.X, rectPos.X + rectSize.X - Size);
            float y = Math.Clamp(pos.Y, rectPos.Y, rectPos.Y + rectSize.Y - Size);
            return new Vector2(x, y);
        }
    }
}
