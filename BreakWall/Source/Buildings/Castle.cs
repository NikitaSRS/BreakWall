using BreakWall.Source.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class Castle : GameObject, IDamageable
{
    public int MaxHealth = 3000;
    public int Health = 3000;
    public bool IsDestroyed => Health <= 0;

    public int BuildersMax = 3;
    public int BuildersAvailable = 3;
    public float BuilderSpeed = 1f; // множитель скорости постройки

    private float _displayedRatio = 1f;
    private Texture2D _texture;

    public Castle(Vector2 position, Texture2D texture)
    {
        Position = position;
        _texture = texture;
    }

    public void TakeDamage(int damage) { Health -= damage; if (Health < 0) Health = 0; }

    public override void Update(GameTime gameTime)
    {
        float target = (float)Health / MaxHealth;
        float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _displayedRatio = MathHelper.Lerp(_displayedRatio, target, delta * 5f);
        if (MathHelper.Distance(_displayedRatio, target) < 0.001f) _displayedRatio = target;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        float ratio = (float)Health / MaxHealth;
        Color color = Color.Lerp(Color.DarkRed, Color.Blue, ratio);
        spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, 192, 192), color);

        int barWidth = 192, barHeight = 10;
        int filled = (int)(barWidth * _displayedRatio);
        int barY = (int)Position.Y - 16;
        spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, barWidth, barHeight), Color.Black);
        Color barColor = _displayedRatio > 0.6f ? Color.LimeGreen : (_displayedRatio > 0.3f ? Color.Orange : Color.Red);
        spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, filled, barHeight), barColor);
    }
}