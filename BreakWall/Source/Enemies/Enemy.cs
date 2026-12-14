using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using BreakWall.Source.Core;
using BreakWall.Source.Buildings;

namespace BreakWall.Source.Enemies
{
    public enum EnemyType { Basic, Tank, Flyer, Fast, Destroyer, Boss }

    public class Enemy : GameObject
    {
        public EnemyType Type = EnemyType.Basic;

        public int MaxHealth = 30;
        public int Health = 30;
        public float Speed = 50f;
        public bool IsDead => Health <= 0;

        // === АТАКА ===
        public int WallDamage = 10;
        public float AttackCooldown = 1f;
        public float AttackRange = 40f;       // ближняя атака
        public bool IsRanged = false;          // дальнобойный?
        public bool IsAoE = false;             // AoE-атака?
        public float AoERadius = 60f;
        private float _attackTimer = 0f;

        // === ПОЛЁТ ===
        public bool CanFly = false;            // летает над постройками

        // === ЦВЕТ ===
        public Color Color = Color.Red;

        private Texture2D _texture;
        private Vector2 _targetPosition;

        public List<Point> Path = new List<Point>();
        public int PathIndex = 0;
        public bool HasPath => Path.Count > 0 && PathIndex < Path.Count;

        public Enemy(Vector2 startPosition, Vector2 targetPosition, Texture2D texture)
        {
            Position = startPosition;
            _targetPosition = targetPosition;
            _texture = texture;
        }

        // Фабричный метод — создаёт врага нужного типа
        public static Enemy Create(EnemyType type, Vector2 start, Vector2 target, Texture2D texture)
        {
            var e = new Enemy(start, target, texture) { Type = type };

            switch (type)
            {
                case EnemyType.Basic:
                    e.MaxHealth = 30; e.Health = 30; e.Speed = 50f;
                    e.WallDamage = 10; e.Color = Color.Red;
                    break;

                case EnemyType.Tank:
                    e.MaxHealth = 120; e.Health = 120; e.Speed = 25f;
                    e.WallDamage = 15; e.AttackCooldown = 1.5f;
                    e.IsRanged = true; e.AttackRange = 120f;
                    e.IsAoE = true; e.AoERadius = 80f;
                    e.Color = Color.DarkOliveGreen;
                    break;

                case EnemyType.Flyer:
                    e.MaxHealth = 20; e.Health = 20; e.Speed = 70f;
                    e.WallDamage = 5; e.Color = Color.Cyan;
                    e.CanFly = true;
                    break;

                case EnemyType.Fast:
                    e.MaxHealth = 15; e.Health = 15; e.Speed = 110f;
                    e.WallDamage = 5; e.AttackCooldown = 0.5f;
                    e.Color = Color.Yellow;
                    break;

                case EnemyType.Destroyer:
                    e.MaxHealth = 150; e.Health = 150; e.Speed = 30f;
                    e.WallDamage = 20; e.AttackCooldown = 1.2f;
                    e.Color = Color.Purple;
                    break;

                case EnemyType.Boss:
                    e.MaxHealth = 500; e.Health = 500; e.Speed = 20f;
                    e.WallDamage = 30; e.AttackCooldown = 1.5f;
                    e.Color = Color.Black;
                    break;
            }

            return e;
        }

        public Point GetTile()
        {
            return new Point((int)((Position.X + 16) / 64), (int)((Position.Y + 16) / 64));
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

        // Проверка столкновения со стенами и башнями (для наземных)
        public IDamageable CheckCollision(List<Wall> walls, List<Tower> towers)
        {
            if (CanFly) return null; // летающие не сталкиваются

            Point myTile = GetTile();

            foreach (var wall in walls)
            {
                if (wall.IsDestroyed || wall.IsGroundSlot) continue;
                int wx = (int)(wall.Position.X / 64);
                int wy = (int)(wall.Position.Y / 64);
                if (wx == myTile.X && wy == myTile.Y) return wall;
            }

            foreach (var tower in towers)
            {
                if (tower.IsDestroyed) continue;
                int tx = (int)(tower.Position.X / 64);
                int ty = (int)(tower.Position.Y / 64);
                if (tx == myTile.X && ty == myTile.Y) return tower;
            }

            if (HasPath)
            {
                Point nextTile = Path[PathIndex];
                foreach (var wall in walls)
                {
                    if (wall.IsDestroyed || wall.IsGroundSlot) continue;
                    int wx = (int)(wall.Position.X / 64);
                    int wy = (int)(wall.Position.Y / 64);
                    if (wx == nextTile.X && wy == nextTile.Y) return wall;
                }
                foreach (var tower in towers)
                {
                    if (tower.IsDestroyed) continue;
                    int tx = (int)(tower.Position.X / 64);
                    int ty = (int)(tower.Position.Y / 64);
                    if (tx == nextTile.X && ty == nextTile.Y) return tower;
                }
            }

            return null;
        }

        public void Attack(IDamageable target, GameTime gameTime, List<IDamageable> allTargets)
        {
            _attackTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_attackTimer < AttackCooldown) return;
            _attackTimer = 0f;

            if (IsAoE)
            {
                // AoE по всем постройкам в радиусе
                foreach (var t in allTargets)
                {
                    if (t.IsDestroyed) continue;
                    if (Vector2.Distance(Position, t.Position) <= AoERadius)
                        t.TakeDamage(WallDamage);
                }
            }
            else
            {
                target.TakeDamage(WallDamage);
            }
        }

        public void AttackCastle(Castle castle, GameTime gameTime)
        {
            _attackTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_attackTimer < AttackCooldown) return;
            _attackTimer = 0f;
            castle.TakeDamage(WallDamage);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (IsDead) return;

            int size = Type == EnemyType.Boss ? 48 : (Type == EnemyType.Tank || Type == EnemyType.Destroyer ? 40 : 32);
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, size, size), Color);

            // Полоска HP (только если повреждён)
            if (Health < MaxHealth)
            {
                int filled = (int)(size * ((float)Health / MaxHealth));
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y - 6, size, 3), Color.Black);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y - 6, filled, 3), Color.LimeGreen);
            }
        }
    }
}