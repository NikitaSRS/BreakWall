using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BreakWall.Source.Core
{
    public abstract class GameObject
    {
        public Vector2 Position;

        // virtual значит, что наследники (стена, враг) могут это переделать под себя
        public virtual void Update(GameTime gameTime) { }
        public virtual void Draw(SpriteBatch spriteBatch) { }
    }
}
