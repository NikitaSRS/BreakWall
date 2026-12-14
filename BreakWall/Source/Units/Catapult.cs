using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using BreakWall.Source.Core;
using BreakWall.Source.Enemies;
using BreakWall.Source.Projectiles;

namespace BreakWall.Source.Units
{
    public class Catapult : GameObject
    {
        public float Range = 350f;
        public float FireRate = 0.4f;
        private float _timer = 0f;
        private Texture2D _texture;

        public Catapult(Vector2 position, Texture2D texture)
        {
            Position = position;
            _texture = texture;
        }

        public void Update(GameTime gameTime, List<Enemy> enemies, List<Projectile> projectiles, Texture2D projectileTexture)
        {
            _timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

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
                // Создаём камень, который летит в точку
                var stone = new Projectile(Position, target.Position, projectileTexture);
                stone.IsAoE = true;
                stone.AoERadius = 80f;
                stone.Damage = 20;
                stone._speed = 200f;
                stone.IgnoreTarget = true;
                projectiles.Add(stone);
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, 28, 28), Color.SaddleBrown);
        }
    }
}