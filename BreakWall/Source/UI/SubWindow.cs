using BreakWall.Source.Buildings;
using BreakWall.Source.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace BreakWall.Source.UI
{
    public class SubWindow
    {
        public bool IsOpen = false;
        public Rectangle Bounds;
        public string Title;
        public List<SubWindowButton> Buttons = new List<SubWindowButton>();
        public ProductionBuilding TargetBuilding;

        private Texture2D _pixel;
        private SpriteFont _font;

        public SubWindow(Texture2D pixel, SpriteFont font)
        {
            _pixel = pixel;
            _font = font;
        }

        public void Open(ProductionBuilding building, int screenWidth, int screenHeight)
        {
            TargetBuilding = building;
            IsOpen = true;
            Title = building.Name;

            int w = 300;
            int h = 60 + building.AvailableUnits.Count * 50;
            Bounds = new Rectangle((screenWidth - w) / 2, (screenHeight - h) / 2, w, h);

            Buttons.Clear();
            for (int i = 0; i < building.AvailableUnits.Count; i++)
            {
                var unit = building.AvailableUnits[i];
                var btn = new SubWindowButton
                {
                    Bounds = new Rectangle(Bounds.X + 20, Bounds.Y + 60 + i * 50, w - 40, 40),
                    Unit = unit,
                    Label = UnitLabel(unit)
                };
                Buttons.Add(btn);
            }
        }

        public void Close()
        {
            IsOpen = false;
            TargetBuilding = null;
            Buttons.Clear();
        }

        private string UnitLabel(ProducedUnit u) => u switch
        {
            ProducedUnit.Archer => "Лучник",
            ProducedUnit.Squad => "Отряд",
            ProducedUnit.Cavalry => "Кавалерия",
            ProducedUnit.Catapult => "Катапульта",
            _ => "?"
        };

        // Возвращает true, если клик обработан (по кнопке)
        public bool Update(MouseState mouse, MouseState prevMouse)
        {
            if (!IsOpen) return false;

            // Закрытие по клику вне окна
            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton == ButtonState.Released)
            {
                Point p = mouse.Position;
                if (!Bounds.Contains(p))
                {
                    Close();
                    return false;
                }

                foreach (var btn in Buttons)
                {
                    if (btn.Bounds.Contains(p))
                    {
                        TargetBuilding.StartProduction(btn.Unit);
                        Close();
                        return true;
                    }
                }
            }
            return false;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (!IsOpen) return;

            // Фон
            spriteBatch.Draw(_pixel, Bounds, Color.Black * 0.85f);
            // Рамка
            spriteBatch.Draw(_pixel, new Rectangle(Bounds.X, Bounds.Y, Bounds.Width, 2), Color.White);
            spriteBatch.Draw(_pixel, new Rectangle(Bounds.X, Bounds.Y + Bounds.Height - 2, Bounds.Width, 2), Color.White);
            spriteBatch.Draw(_pixel, new Rectangle(Bounds.X, Bounds.Y, 2, Bounds.Height), Color.White);
            spriteBatch.Draw(_pixel, new Rectangle(Bounds.X + Bounds.Width - 2, Bounds.Y, 2, Bounds.Height), Color.White);

            // Заголовок
            spriteBatch.DrawString(_font, Title, new Vector2(Bounds.X + 20, Bounds.Y + 15), Color.Yellow);

            // Кнопки
            foreach (var btn in Buttons)
            {
                spriteBatch.Draw(_pixel, btn.Bounds, Color.DarkSlateGray);
                spriteBatch.DrawString(_font, btn.Label, new Vector2(btn.Bounds.X + 10, btn.Bounds.Y + 8), Color.White);
            }
        }
    }

    public class SubWindowButton
    {
        public Rectangle Bounds;
        public ProducedUnit Unit;
        public string Label;
    }
}