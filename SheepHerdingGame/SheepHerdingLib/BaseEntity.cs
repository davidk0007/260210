using System;
using System.Numerics;

namespace SheepHerdingLib
{
    public abstract class BaseEntity
    {
        public Vector2 Position { get; set; }
        public float Speed { get; set; }
        public float Size { get; set; } = 20f; // Radius or diameter? Usually diameter for collision check (Size/2 + Size/2)
        public Vector2 Velocity { get; set; }

        // FDS: MoveRandomly() is a major function name. But BaseEntity might just have Move().
        // The specific movement logic is in Sheep/Wolf.
        // We'll keep Move() abstract or virtual.
        // FDS says "BaseEntity: Common properties... parent class".

        public abstract void Move(float deltaTime, Vector2 bounds);

        public bool CheckCollision(BaseEntity other)
        {
            // Simple distance based collision
            float distance = Vector2.Distance(this.Position, other.Position);
            // Assuming Size is diameter, radius = Size / 2
            float combinedRadius = (this.Size / 2) + (other.Size / 2);
            return distance < combinedRadius;
        }
    }
}
