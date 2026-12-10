using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using BreakWall.Source.Core;

namespace BreakWall.Source.Buildings
{
    public class Castle : GameObject
    {
        public int MaxHealth = 1000;
        public int Health = 1000;
        public bool IsDestroyed => Health <= 0;

        private Texture2D _texture;

        public Castle(Vector2 position, Texture2D texture)
        {
            Position = position;
            _texture = texture;
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            // Цвет замка зависит от HP: синий → тёмно-красный
            float ratio = (float)Health / MaxHealth;
            Color color = Color.Lerp(Color.DarkRed, Color.Blue, ratio);

            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, 64, 64), color);

            // Полоска HP над замком (всегда видна, т.к. это главная цель)
            int barWidth = 64;
            int barHeight = 8;
            int filled = (int)(barWidth * ratio);
            int barY = (int)Position.Y - 14;

            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, barWidth, barHeight), Color.Black);
            Color barColor = ratio > 0.6f ? Color.LimeGreen : (ratio > 0.3f ? Color.Orange : Color.Red);
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, filled, barHeight), barColor);
        }
    }
}
