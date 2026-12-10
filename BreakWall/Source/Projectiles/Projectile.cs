using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using BreakWall.Source.Core;
using BreakWall.Source.Enemies;

namespace BreakWall.Source.Projectiles
{
    public class Projectile : GameObject
    {
        public bool IsDead = false;
        public int Damage = 10;

        // === AoE ===
        public bool IsAoE = false;
        public float AoERadius = 80f;
        public bool IgnoreTarget = false; // если true — летим в точку, а не в врага

        private Vector2 _targetPosition;
        private Enemy _targetEnemy;
        private float _speed = 300f;
        private Texture2D _texture;

        // Конструктор для обычной стрелы (летит в врага)
        public Projectile(Vector2 startPosition, Enemy target, Texture2D texture)
        {
            Position = startPosition;
            _targetEnemy = target;
            _targetPosition = target.Position;
            _texture = texture;
        }

        // Конструктор для камня катапульты (летит в точку)
        public Projectile(Vector2 startPosition, Vector2 targetPoint, Texture2D texture)
        {
            Position = startPosition;
            _targetPosition = targetPoint;
            _targetEnemy = null;
            _texture = texture;
        }

        public void Update(GameTime gameTime, List<Enemy> enemies)
        {
            if (IsDead) return;

            // Если летим в врага и он жив — обновляем цель
            if (!IgnoreTarget && _targetEnemy != null)
            {
                if (_targetEnemy.IsDead)
                {
                    IsDead = true;
                    return;
                }
                _targetPosition = _targetEnemy.Position;
            }

            Vector2 direction = _targetPosition - Position;
            float distance = direction.Length();
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (distance < 10f)
            {
                // Попали
                if (IsAoE)
                {
                    // Урон по площади
                    foreach (var enemy in enemies)
                    {
                        if (enemy.IsDead) continue;
                        if (Vector2.Distance(_targetPosition, enemy.Position) <= AoERadius)
                        {
                            enemy.Health -= Damage;
                        }
                    }
                }
                else
                {
                    // Обычный урон
                    if (_targetEnemy != null && !_targetEnemy.IsDead)
                        _targetEnemy.Health -= Damage;
                }
                IsDead = true;
            }
            else
            {
                direction.Normalize();
                Position += direction * _speed * delta;
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (IsDead) return;
            int size = IsAoE ? 10 : 6;
            Color color = IsAoE ? Color.Orange : Color.Yellow;
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, size, size), color);
        }
    }
}