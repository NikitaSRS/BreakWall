using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using BreakWall.Source.Core;
using BreakWall.Source.Units;

namespace BreakWall.Source.Buildings
{
    public class Tower : GameObject, IDamageable
    {
        private Texture2D _texture;

        public int MaxHealth = 200;
        public int Health = 200;
        public bool IsDestroyed => Health <= 0;

        // На башне может сидеть лучник ИЛИ катапульта (но не оба)
        public Archer ArcherOnTower = null;
        public Catapult CatapultOnTower = null;

        // Бонус к радиусу для лучника на башне
        public float RangeBonus = 50f;

        public Tower(Vector2 position, Texture2D texture)
        {
            Position = position;
            _texture = texture;
        }

        public bool TryPlaceArcher(Texture2D archerTexture)
        {
            if (ArcherOnTower != null || CatapultOnTower != null) return false;
            Vector2 pos = Position + new Vector2(22, 18);
            ArcherOnTower = new Archer(pos, archerTexture);
            ArcherOnTower.Range += RangeBonus; // бонус
            return true;
        }

        public bool TryPlaceCatapult(Texture2D catapultTexture)
        {
            if (ArcherOnTower != null || CatapultOnTower != null) return false;
            Vector2 pos = Position + new Vector2(18, 18);
            CatapultOnTower = new Catapult(pos, catapultTexture);
            return true;
        }

        public void TakeDamage(int damage) => Health -= damage;

        public override void Draw(SpriteBatch spriteBatch)
        {
            float ratio = (float)Health / MaxHealth;
            Color color = Color.Lerp(Color.DarkRed, Color.DarkSlateGray, ratio);

            // Башня рисуется чуть больше и темнее стены
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, 64, 64), color);

            // Зубцы башни (визуальный маркер)
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X + 8, (int)Position.Y - 4, 12, 8), Color.Black);
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X + 26, (int)Position.Y - 4, 12, 8), Color.Black);
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X + 44, (int)Position.Y - 4, 12, 8), Color.Black);

            // Полоска HP — только после повреждения
            if (Health < MaxHealth)
            {
                int barWidth = 64;
                int barHeight = 6;
                int filled = (int)(barWidth * ratio);
                int barY = (int)Position.Y - 14;

                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, barWidth, barHeight), Color.Black);
                Color barColor = ratio > 0.6f ? Color.LimeGreen : (ratio > 0.3f ? Color.Orange : Color.Red);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, filled, barHeight), barColor);
            }
        }
    }
}