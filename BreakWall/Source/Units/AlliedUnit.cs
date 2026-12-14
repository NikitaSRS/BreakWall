using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using BreakWall.Source.Core;
using BreakWall.Source.Enemies;

namespace BreakWall.Source.Units
{
    public enum AllyType { Cavalry, Squad }

    public class AlliedUnit : GameObject
    {
        public AllyType Type;
        public int MaxHealth = 50;
        public int Health = 50;
        public float Speed = 60f;
        public int Damage = 10;
        public float AttackRange = 40f;
        public float AttackCooldown = 1f;
        private float _attackTimer = 0f;

        public bool IsDead => Health <= 0;
        public bool IsSelected = false;

        private Vector2 _moveTarget;
        public bool HasMoveTarget = false;

        private Texture2D _texture;
        public Color Color = Color.LightBlue;

        public AlliedUnit(Vector2 position, Texture2D texture)
        {
            Position = position;
            _texture = texture;
            _moveTarget = position;
        }

        public static AlliedUnit Create(AllyType type, Vector2 position, Texture2D texture)
        {
            var u = new AlliedUnit(position, texture) { Type = type };

            switch (type)
            {
                case AllyType.Cavalry:
                    u.MaxHealth = 120; u.Health = 120;
                    u.Speed = 90f; u.Damage = 25;
                    u.AttackRange = 50f; u.AttackCooldown = 0.8f;
                    u.Color = Color.Goldenrod;
                    break;

                case AllyType.Squad:
                    u.MaxHealth = 30; u.Health = 30;
                    u.Speed = 50f; u.Damage = 10;
                    u.AttackRange = 40f; u.AttackCooldown = 1f;
                    u.Color = Color.LightBlue;
                    break;
            }
            return u;
        }

        public void SetMoveTarget(Vector2 target)
        {
            _moveTarget = target;
            HasMoveTarget = true;
        }

        public void Update(GameTime gameTime, List<Enemy> enemies)
        {
            if (IsDead) return;
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Движение к цели
            if (HasMoveTarget)
            {
                Vector2 dir = _moveTarget - Position;
                if (dir.Length() < 5f)
                {
                    HasMoveTarget = false;
                }
                else
                {
                    dir.Normalize();
                    Position += dir * Speed * delta;
                }
            }

            // Атака ближайшего врага в радиусе
            Enemy target = null;
            float closest = float.MaxValue;
            foreach (var e in enemies)
            {
                if (e.IsDead) continue;
                float dist = Vector2.Distance(Position, e.Position);
                if (dist <= AttackRange && dist < closest)
                {
                    closest = dist;
                    target = e;
                }
            }

            if (target != null)
            {
                _attackTimer += delta;
                if (_attackTimer >= AttackCooldown)
                {
                    _attackTimer = 0f;
                    target.Health -= Damage;
                }
            }
        }

        public void TakeDamage(int damage) => Health -= damage;

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (IsDead) return;
            int size = Type == AllyType.Cavalry ? 36 : 28;
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, size, size), Color);

            // Выделение — жёлтая рамка
            if (IsSelected)
            {
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X - 2, (int)Position.Y - 2, size + 4, 3), Color.Yellow);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X - 2, (int)Position.Y + size - 1, size + 4, 3), Color.Yellow);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X - 2, (int)Position.Y - 2, 3, size + 4), Color.Yellow);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X + size - 1, (int)Position.Y - 2, 3, size + 4), Color.Yellow);
            }

            // Полоска HP
            if (Health < MaxHealth)
            {
                int filled = (int)(size * ((float)Health / MaxHealth));
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y - 6, size, 3), Color.Black);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y - 6, filled, 3), Color.LimeGreen);
            }
        }
    }
}