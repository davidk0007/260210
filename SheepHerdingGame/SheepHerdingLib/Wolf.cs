using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;

namespace SheepHerdingLib
{
    public class Wolf : BaseEntity
    {
        private Vector2 _moveDirection;
        private float _changeDirTimer = 0f;

        public Wolf()
        {
            _moveDirection = GetRandomDirection();
            Speed = 80f;
        }

        public override void Move(float deltaTime, Vector2 bounds)
        {
            MoveRandomly(deltaTime);
            Position += _moveDirection * Speed * deltaTime;
            KeepInBounds(bounds);
        }

        public void Move(float deltaTime, Vector2 bounds, TargetZone zone, List<Sheep> sheepList)
        {
            Sheep? nearestSheep = GetNearestSheep(sheepList);

            if (nearestSheep != null)
            {
                Vector2 direction = Vector2.Normalize(nearestSheep.Position - Position);
                // Smooth turn towards sheep? Or instant? Instant is easier for "Hunt".
                _moveDirection = direction;
            }
            else
            {
                MoveRandomly(deltaTime);
            }

            Vector2 desiredPos = Position + _moveDirection * Speed * deltaTime;

            // Check Zone Avoidance
            if (CheckZoneCollision(desiredPos, zone))
            {
                // Reflect away from zone center
                Vector2 zoneCenter = new Vector2(zone.Position.X + zone.Size.X / 2, zone.Position.Y + zone.Size.Y / 2);
                Vector2 awayFromZone = Vector2.Normalize(Position - zoneCenter);
                _moveDirection = awayFromZone;
                desiredPos = Position + _moveDirection * Speed * deltaTime;
            }

            // Screen Bounds Check
            if (desiredPos.X <= 0 || desiredPos.X >= bounds.X - Size)
            {
                _moveDirection.X *= -1;
                desiredPos.X = Math.Clamp(desiredPos.X, 0, bounds.X - Size);
            }
            if (desiredPos.Y <= 0 || desiredPos.Y >= bounds.Y - Size)
            {
                _moveDirection.Y *= -1;
                desiredPos.Y = Math.Clamp(desiredPos.Y, 0, bounds.Y - Size);
            }

            Position = desiredPos;
        }

        private void MoveRandomly(float deltaTime)
        {
            _changeDirTimer -= deltaTime;
            if (_changeDirTimer <= 0)
            {
                _moveDirection = GetRandomDirection();
                _changeDirTimer = (float)Random.Shared.NextDouble() * 2.0f + 0.5f;
            }
        }

        private Vector2 GetRandomDirection()
        {
            float angle = (float)Random.Shared.NextDouble() * 2f * (float)Math.PI;
            return new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        }

        private void KeepInBounds(Vector2 bounds)
        {
             float x = Math.Clamp(Position.X, 0, bounds.X - Size);
             float y = Math.Clamp(Position.Y, 0, bounds.Y - Size);
             Position = new Vector2(x, y);
        }

        private bool CheckZoneCollision(Vector2 pos, TargetZone zone)
        {
            return pos.X < zone.Position.X + zone.Size.X &&
                   pos.X + Size > zone.Position.X &&
                   pos.Y < zone.Position.Y + zone.Size.Y &&
                   pos.Y + Size > zone.Position.Y;
        }

        private Sheep? GetNearestSheep(List<Sheep> sheepList)
        {
            Sheep? nearest = null;
            float minDist = float.MaxValue;

            foreach (var sheep in sheepList)
            {
                // Wolves can't enter zone, so they ignore sheep inside zone (Captured)
                if (sheep.IsCaptured) continue;

                float dist = Vector2.Distance(Position, sheep.Position);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = sheep;
                }
            }
            return nearest;
        }
    }
}
