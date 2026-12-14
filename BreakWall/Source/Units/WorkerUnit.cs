using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using BreakWall.Source.Core;

namespace BreakWall.Source.Units
{
    public class WorkerUnit : GameObject
    {
        public enum UnitKind { Archer = 0, Squad = 1, Cavalry = 2, Catapult = 3 }
        public UnitKind Kind;

        public bool IsSelected = false;
        public bool IsDead = false;

        private Texture2D _texture;
        public Color Color = Color.LimeGreen;

        public WorkerUnit(Vector2 position, Texture2D texture, UnitKind kind)
        {
            Position = position;
            _texture = texture;
            Kind = kind;

            Color = kind switch
            {
                UnitKind.Archer => Color.LimeGreen,
                UnitKind.Squad => Color.LightBlue,
                UnitKind.Cavalry => Color.Goldenrod,
                UnitKind.Catapult => Color.SaddleBrown,
                _ => Color.White
            };
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (IsDead) return;
            int size = Kind == UnitKind.Cavalry ? 36 : 28;
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, size, size), Color);

            if (IsSelected)
            {
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X - 2, (int)Position.Y - 2, size + 4, 3), Color.Yellow);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X - 2, (int)Position.Y + size - 1, size + 4, 3), Color.Yellow);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X - 2, (int)Position.Y - 2, 3, size + 4), Color.Yellow);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X + size - 1, (int)Position.Y - 2, 3, size + 4), Color.Yellow);
            }
        }
    }
}