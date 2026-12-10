using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using BreakWall.Source.Core;

namespace BreakWall.Source.Buildings
{
    public class Wall : GameObject
    {
        private Texture2D _texture;
        public bool HasArcher = false; // Занято ли место лучником

        public Wall(Vector2 position, Texture2D texture)
        {
            Position = position;
            _texture = texture;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, Position, Color.Gray); // Стена серая
        }
    }
}
