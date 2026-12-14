using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using BreakWall.Source.Core;

namespace BreakWall.Source.Buildings
{
    public enum ProducedUnit { Archer, Squad, Cavalry, Catapult }

    public class ProductionBuilding : GameObject, IDamageable
    {
        public int MaxHealth = 300;
        public int Health = 300;
        public bool IsDestroyed => Health <= 0;

        public string Name;                     // "Казарма", "Арсенал", "Инженерная"
        public List<ProducedUnit> AvailableUnits = new List<ProducedUnit>();

        // Производство
        public ProducedUnit? CurrentProduction = null;
        public float ProductionTime = 5f;
        public float ProductionProgress = 0f;
        public bool IsProducing => CurrentProduction != null;

        // Готовые юниты ждут рядом
        public List<GameObject> ReadyUnits = new List<GameObject>();

        private Texture2D _texture;
        public Color Color = Color.Brown;

        public ProductionBuilding(Vector2 position, Texture2D texture, string name, params ProducedUnit[] units)
        {
            Position = position;
            _texture = texture;
            Name = name;
            AvailableUnits.AddRange(units);
        }

        public void TakeDamage(int damage) { Health -= damage; if (Health < 0) Health = 0; }

        public bool StartProduction(ProducedUnit unit)
        {
            if (IsProducing) return false;
            if (!AvailableUnits.Contains(unit)) return false;
            CurrentProduction = unit;
            ProductionProgress = 0f;
            return true;
        }

        public void Update(GameTime gameTime)
        {
            if (!IsProducing) return;
            float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
            ProductionProgress += delta / ProductionTime;
            if (ProductionProgress >= 1f)
            {
                ProductionProgress = 0f;
                // Юнит готов — Game1 заберёт CurrentProduction и создаст юнита
            }
        }

        public void ClearProduction()
        {
            CurrentProduction = null;
            ProductionProgress = 0f;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            float ratio = (float)Health / MaxHealth;
            Color color = Color.Lerp(Color.DarkRed, Color, ratio);
            spriteBatch.Draw(_texture, new Rectangle((int)Position.X, (int)Position.Y, 64, 64), color);

            // Полоска производства
            if (IsProducing)
            {
                int barWidth = 64, barHeight = 5;
                int filled = (int)(barWidth * ProductionProgress);
                int barY = (int)Position.Y - 10;
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, barWidth, barHeight), Color.Black);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, filled, barHeight), Color.Cyan);
            }

            // Полоска HP
            if (Health < MaxHealth)
            {
                int barWidth = 64, barHeight = 5;
                int filled = (int)(barWidth * ratio);
                int barY = (int)Position.Y - 4;
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, barWidth, barHeight), Color.Black);
                spriteBatch.Draw(_texture, new Rectangle((int)Position.X, barY, filled, barHeight), Color.LimeGreen);
            }
        }
    }
}