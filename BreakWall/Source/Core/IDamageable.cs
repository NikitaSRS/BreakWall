using Microsoft.Xna.Framework;

namespace BreakWall.Source.Core
{
    public interface IDamageable
    {
        void TakeDamage(int damage);
        bool IsDestroyed { get; }
        Vector2 Position { get; }
    }
}