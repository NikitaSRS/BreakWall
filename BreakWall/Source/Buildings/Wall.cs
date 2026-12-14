using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using BreakWall.Source.Core;
using BreakWall.Source.Units;

namespace BreakWall.Source.Buildings
{
    public class Wall : GameObject, IDamageable
    {
        private Texture2D _texture;
        public Archer ArcherOnWall = null;
        public bool IsGroundSlot = false;

        public int MaxHealth = 100;
        public int Health = 100;
        public bool IsDestroyed => Health <= 0;

        public Wall(Vector2 position, Texture2D texture)
        {
            Position = position;
            _texture = texture;
        }

        public bool TryPlaceArcher(Texture2D archerTexture)
        {
            if (ArcherOnWall != null) return false;
            Vector2 archerPos = Position + new Vector2(22, 22);
            ArcherOnWall = new Archer(archerPos, archerTexture);
            return true;
        }

        public void TakeDamage(int damage) => Health -= damage;

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (IsGroundSlot) return;

            float ratio = (float)Health / MaxHealth;
            Color color = Color.Lerp(Color.DarkRed, Color.Gray, ratio);
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, 64, 64), color);

            // Полоска HP — ТОЛЬКО если стена повреждена
            if (Health < MaxHealth)
            {
                int barWidth = 64;
                int barHeight = 6;
                int filled = (int)(barWidth * ratio);
                int barY = (int)Position.Y - 10;

                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, barWidth, barHeight), Color.Black);

                Color barColor = ratio > 0.6f ? Color.LimeGreen : (ratio > 0.3f ? Color.Orange : Color.Red);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, filled, barHeight), barColor);
            }
        }

    }
}