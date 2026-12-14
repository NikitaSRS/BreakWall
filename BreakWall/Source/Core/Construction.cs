using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using BreakWall.Source.Core;

namespace BreakWall.Source.Core
{
    public class Construction : GameObject
    {
        public float Progress = 0f;        // 0..1
        public float BuildTime = 3f;       // секунд
        public bool IsDone => Progress >= 1f;
        public System.Action OnComplete;   // что сделать по завершении
        public Point Tile;
        public bool AssignedBuilder = false;

        private Texture2D _texture;

        public Construction(Vector2 position, Point tile, float buildTime, Texture2D texture)
        {
            Position = position;
            Tile = tile;
            BuildTime = buildTime;
            _texture = texture;
        }

        public void Update(GameTime gameTime, float speedMultiplier)
        {
            if (IsDone) return;
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Progress += (delta / BuildTime) * speedMultiplier;
            if (Progress >= 1f) Progress = 1f;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            // Полупрозрачный квадрат + полоска прогресса
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, 64, 64), Color.Gray * 0.4f);
            int barWidth = 64, barHeight = 6;
            int filled = (int)(barWidth * Progress);
            int barY = (int)Position.Y - 10;
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, barWidth, barHeight), Color.Black);
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, filled, barHeight), Color.Yellow);
        }
    }
}