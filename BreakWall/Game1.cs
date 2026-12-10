using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using BreakWall.Source.Core;
using BreakWall.Source.Buildings;
using System.Collections.Generic;

namespace BreakWall
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // Наши игровые объекты
        private Grid _grid;
        private Castle _castle;
        private List<Wall> _walls = new List<Wall>();

        // Текстуры (пока просто цветные квадраты, потом заменишь на картинки)
        private Texture2D _castleTex;
        private Texture2D _wallTex;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            _grid = new Grid();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Создаем простые текстуры-заглушки (1x1 пиксель, растянутый до 64x64)
            _castleTex = new Texture2D(GraphicsDevice, 1, 1);
            _castleTex.SetData(new[] { Color.Blue }); // Замок синий

            _wallTex = new Texture2D(GraphicsDevice, 1, 1);
            _wallTex.SetData(new[] { Color.Gray });   // Стена серая

            // Ставим замок в центр экрана
            _castle = new Castle(new Vector2(400, 300), _castleTex);
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();

            // Простая логика постройки стены:
            // Если нажали ЛКМ, и клетка свободна — ставим стену
            MouseState mouse = Mouse.GetState();
            if (mouse.LeftButton == ButtonState.Pressed)
            {
                Point tile = _grid.GetTileFromPosition(new Vector2(mouse.X, mouse.Y));

                // Проверка, что не вышли за границы сетки
                if (tile.X >= 0 && tile.X < _grid.Width && tile.Y >= 0 && tile.Y < _grid.Height)
                {
                    if (!_grid.IsOccupied[tile.X, tile.Y]) // Если пусто
                    {
                        _grid.IsOccupied[tile.X, tile.Y] = true; // Занять место

                        // Создать стену в этой клетке
                        Vector2 pos = new Vector2(tile.X * _grid.TileSize, tile.Y * _grid.TileSize);
                        _walls.Add(new Wall(pos, _wallTex));
                    }
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue); // Фон

            _spriteBatch.Begin();

            _castle.Draw(_spriteBatch); // Рисуем замок

            foreach (var wall in _walls)
            {
                // Рисуем стены. spriteBatch.Draw с текстурой 1x1 растягивает её до нужного размера.
                // Но так как мы передали текстуру в Wall, там просто Color.White, она будет 1x1.
                // Временно нарисуем прямоугольники вручную, чтобы было видно.
                // В будущем ты заменишь _wallTex на нормальную картинку 64x64.
                _spriteBatch.Draw(_wallTex, new Rectangle((int)wall.Position.X, (int)wall.Position.Y, _grid.TileSize, _grid.TileSize), Color.Gray);
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
