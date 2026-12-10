using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using BreakWall.Source.Core;
using BreakWall.Source.Enemies;
using BreakWall.Source.Projectiles;

namespace BreakWall.Source.Units
{
    public class Archer : GameObject
    {
        public float Range = 150f;
        public float FireRate = 1f; // выстрелов в секунду
        private float _timer = 0f;
        private Texture2D _texture;

        public Archer(Vector2 position, Texture2D texture)
        {
            Position = position;
            _texture = texture;
        }

        public void Update(GameTime gameTime, List<Enemy> enemies, List<Projectile> projectiles, Texture2D projectileTexture)
        {
            _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Ищем ближайшего живого врага в радиусе
            Enemy target = null;
            float closestDist = float.MaxValue;

            foreach (var enemy in enemies)
            {
                if (enemy.IsDead) continue;
                float dist = Vector2.Distance(Position, enemy.Position);
                if (dist <= Range && dist < closestDist)
                {
                    closestDist = dist;
                    target = enemy;
                }
            }

            if (target != null && _timer >= 1f / FireRate)
            {
                _timer = 0f;
                var arrow = new Projectile(Position, target, projectileTexture);
                arrow.Damage = 10;
                projectiles.Add(arrow);
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            // Маленький зелёный квадрат 20x20 поверх стены
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, 20, 20), Color.LimeGreen);
        }
    }
}
