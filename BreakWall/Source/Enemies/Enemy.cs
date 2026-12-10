using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using BreakWall.Source.Core;
using BreakWall.Source.Buildings;

namespace BreakWall.Source.Enemies
{
    public class Enemy : GameObject
    {
        public int Health = 30;
        public float Speed = 50f;
        public bool IsDead => Health <= 0;

        public int WallDamage = 10;
        public float AttackCooldown = 1f;
        private float _attackTimer = 0f;

        private Texture2D _texture;
        private Vector2 _targetPosition;

        public List<Point> Path = new List<Point>();
        public int PathIndex = 0;
        public bool HasPath => Path.Count > 0 && PathIndex < Path.Count;

        // Текущая стена, которую бьём (чтобы не искать каждый кадр)
        public Wall CurrentTargetWall = null;

        public Enemy(Vector2 startPosition, Vector2 targetPosition, Texture2D texture)
        {
            Position = startPosition;
            _targetPosition = targetPosition;
            _texture = texture;
        }

        // Возвращает клетку, в которой находится враг (по центру спрайта)
        public Point GetTile()
        {
            return new Point((int)((Position.X + 16) / 64), (int)((Position.Y + 16) / 64));
        }

        // Проверяем, не уткнулись ли мы в стену ПРЯМО СЕЙЧАС
        // (стена в той же клетке, что и враг, или в соседней по направлению движения)
        public Wall CheckWallCollision(List<Wall> walls)
        {
            Point myTile = GetTile();

            // 1. Стена в той же клетке
            foreach (var wall in walls)
            {
                if (wall.IsDestroyed || wall.IsGroundSlot) continue;
                int wx = (int)(wall.Position.X / 64);
                int wy = (int)(wall.Position.Y / 64);
                if (wx == myTile.X && wy == myTile.Y)
                    return wall;
            }

            // 2. Стена в следующей клетке пути (если есть путь)
            if (HasPath)
            {
                Point nextTile = Path[PathIndex];
                foreach (var wall in walls)
                {
                    if (wall.IsDestroyed || wall.IsGroundSlot) continue;
                    int wx = (int)(wall.Position.X / 64);
                    int wy = (int)(wall.Position.Y / 64);
                    if (wx == nextTile.X && wy == nextTile.Y)
                        return wall;
                }
            }

            return null;
        }

        public override void Update(GameTime gameTime)
        {
            if (IsDead) return;
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (!HasPath)
            {
                MoveTowards(_targetPosition, delta);
                return;
            }

            Vector2 nextPoint = new Vector2(Path[PathIndex].X * 64 + 32, Path[PathIndex].Y * 64 + 32);
            Vector2 direction = nextPoint - Position;

            if (direction.Length() < 5f)
            {
                PathIndex++;
                return;
            }

            direction.Normalize();
            Position += direction * Speed * delta;
        }

        private void MoveTowards(Vector2 target, float delta)
        {
            Vector2 dir = target - Position;
            if (dir.Length() > 1f)
            {
                dir.Normalize();
                Position += dir * Speed * delta;
            }
        }

        public void AttackWall(Wall wall, GameTime gameTime)
        {
            _attackTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_attackTimer >= AttackCooldown)
            {
                _attackTimer = 0f;
                wall.TakeDamage(WallDamage);
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (IsDead) return;
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, 32, 32), Color.Red);

            if (Health < 30)
            {
                int filled = (int)(32 * ((float)Health / 30));
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y - 6, 32, 3), Color.Black);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y - 6, filled, 3), Color.Red);
            }
        }
        // Атака замка — та же логика, что и со стеной
        public void AttackCastle(Castle castle, GameTime gameTime)
        {
            _attackTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_attackTimer >= AttackCooldown)
            {
                _attackTimer = 0f;
                castle.TakeDamage(WallDamage); // тот же урон, что и стенам
            }
        }
    }
}