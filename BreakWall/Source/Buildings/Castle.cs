using BreakWall.Source.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BreakWall.Source.Buildings
{
    public class Castle : GameObject
    {
        public int Health = 100;
        private Texture2D _texture; // Картинка замка

        public Castle(Vector2 position, Texture2D texture)
        {
            Position = position;
            _texture = texture;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            // Рисуем замок на экране
            spriteBatch.Draw(_texture, Position, Color.White);
        }
    }
}
