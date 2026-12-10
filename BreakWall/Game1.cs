using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using BreakWall.Source.Core;
using BreakWall.Source.Buildings;
using BreakWall.Source.Enemies;
using BreakWall.Source.Projectiles;
using BreakWall.Source.Managers;
using BreakWall.Source.Units;
using System.Collections.Generic;

namespace BreakWall
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Grid _grid;
        private Castle _castle;
        private List<Wall> _walls = new List<Wall>();
        private List<Tower> _towers = new List<Tower>();
        private List<Enemy> _enemies = new List<Enemy>();
        private List<Projectile> _projectiles = new List<Projectile>();

        private WaveManager _waves = new WaveManager();
        private BuildManager _build = new BuildManager();

        private Texture2D _castleTex, _wallTex, _towerTex, _enemyTex, _archerTex, _catapultTex, _projectileTex;
        private SpriteFont _font;

        private MouseState _previousMouse;
        private KeyboardState _previousKeyboard;

        public int Gold = 150;
        private Point _castleTile = new Point(7, 5);
        private bool _gameOver = false;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            ResetGame();
            base.Initialize();
        }

        private void ResetGame()
        {
            _grid = new Grid();
            _grid.IsOccupied[_castleTile.X, _castleTile.Y] = true;

            _walls.Clear();
            _towers.Clear();
            _enemies.Clear();
            _projectiles.Clear();

            _waves = new WaveManager();
            _build = new BuildManager();
            Gold = 150;
            _gameOver = false;

            Vector2 castlePos = new Vector2(_castleTile.X * 64, _castleTile.Y * 64);
            _castle = new Castle(castlePos, _castleTex ?? MakePixel(Color.Blue));
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _castleTex = MakePixel(Color.Blue);
            _wallTex = MakePixel(Color.Gray);
            _towerTex = MakePixel(Color.DarkSlateGray);
            _enemyTex = MakePixel(Color.Red);
            _archerTex = MakePixel(Color.LimeGreen);
            _catapultTex = MakePixel(Color.SaddleBrown);
            _projectileTex = MakePixel(Color.Yellow);

            _font = Content.Load<SpriteFont>("DefaultFont");

            Vector2 castlePos = new Vector2(_castleTile.X * 64, _castleTile.Y * 64);
            _castle = new Castle(castlePos, _castleTex);
        }

        private Texture2D MakePixel(Color color)
        {
            var tex = new Texture2D(GraphicsDevice, 1, 1);
            tex.SetData(new[] { color });
            return tex;
        }

        protected override void Update(GameTime gameTime)
        {
            var keyboard = Keyboard.GetState();
            var mouse = Mouse.GetState();

            if (keyboard.IsKeyDown(Keys.Escape)) Exit();

            if (_gameOver)
            {
                if (keyboard.IsKeyDown(Keys.R) && _previousKeyboard.IsKeyUp(Keys.R)) ResetGame();
                _previousKeyboard = keyboard;
                _previousMouse = mouse;
                return;
            }

            if (keyboard.IsKeyDown(Keys.D1)) _build.SelectMode(BuildMode.Wall, _waves);
            if (keyboard.IsKeyDown(Keys.D2)) _build.SelectMode(BuildMode.Archer, _waves);
            if (keyboard.IsKeyDown(Keys.D3)) _build.SelectMode(BuildMode.Tower, _waves);
            if (keyboard.IsKeyDown(Keys.D4)) _build.SelectMode(BuildMode.Catapult, _waves);

            if (keyboard.IsKeyDown(Keys.Enter) && _previousKeyboard.IsKeyUp(Keys.Enter) && !_waves.WaveInProgress)
                _waves.StartNextWave();

            // ЛКМ — постройка
            if (mouse.LeftButton == ButtonState.Pressed && _previousMouse.LeftButton == ButtonState.Released)
            {
                Point tile = _grid.GetTileFromPosition(new Vector2(mouse.X, mouse.Y));
                if (IsInsideGrid(tile)) HandleBuildClick(tile);
            }

            // ПКМ — посадить лучника или поставить катапульту
            if (mouse.RightButton == ButtonState.Pressed && _previousMouse.RightButton == ButtonState.Released)
            {
                Point tile = _grid.GetTileFromPosition(new Vector2(mouse.X, mouse.Y));
                HandlePlaceUnitClick(tile);
            }

            if (_waves.ShouldSpawnEnemy(gameTime))
            {
                var enemy = new Enemy(new Vector2(0, 0), _castle.Position, _enemyTex);
                enemy.Path = Pathfinder.FindPath(new Point(0, 0), _castleTile, _grid.IsOccupied, _grid.Width, _grid.Height);
                _enemies.Add(enemy);
                _waves.EnemiesAlive++;
            }

            // Враги
            foreach (var enemy in _enemies)
            {
                if (enemy.IsDead) continue;
                Point enemyTile = enemy.GetTile();

                if (enemyTile == _castleTile)
                {
                    enemy.AttackCastle(_castle, gameTime);
                    continue;
                }

                Wall wallInFront = enemy.CheckWallCollision(_walls);
                if (wallInFront != null)
                {
                    enemy.AttackWall(wallInFront, gameTime);
                    continue;
                }

                // Проверка башни (башня тоже блокирует)
                Tower towerInFront = CheckTowerCollision(enemy);
                if (towerInFront != null)
                {
                    towerInFront.TakeDamage(enemy.WallDamage);
                    continue;
                }

                enemy.Update(gameTime);
            }

            if (_castle.IsDestroyed) _gameOver = true;

            // Разрушенные стены
            for (int i = _walls.Count - 1; i >= 0; i--)
            {
                if (_walls[i].IsDestroyed)
                {
                    int wx = (int)(_walls[i].Position.X / 64);
                    int wy = (int)(_walls[i].Position.Y / 64);
                    _grid.IsOccupied[wx, wy] = false;
                    _walls.RemoveAt(i);
                    RecalculateAllPaths();
                }
            }

            // Разрушенные башни
            for (int i = _towers.Count - 1; i >= 0; i--)
            {
                if (_towers[i].IsDestroyed)
                {
                    int wx = (int)(_towers[i].Position.X / 64);
                    int wy = (int)(_towers[i].Position.Y / 64);
                    _grid.IsOccupied[wx, wy] = false;
                    _towers.RemoveAt(i);
                    RecalculateAllPaths();
                }
            }

            // Лучники на стенах
            foreach (var wall in _walls)
                wall.ArcherOnWall?.Update(gameTime, _enemies, _projectiles, _projectileTex);

            // Лучники и катапульты на башнях
            foreach (var tower in _towers)
            {
                tower.ArcherOnTower?.Update(gameTime, _enemies, _projectiles, _projectileTex);
                tower.CatapultOnTower?.Update(gameTime, _enemies, _projectiles, _projectileTex);
            }

            // Снаряды — теперь с enemies
            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                _projectiles[i].Update(gameTime, _enemies);
                if (_projectiles[i].IsDead) _projectiles.RemoveAt(i);
            }

            // Смерть врагов
            foreach (var enemy in _enemies.ToArray())
            {
                if (enemy.IsDead)
                {
                    Gold += 10;
                    _waves.OnEnemyKilled();
                }
            }
            _enemies.RemoveAll(e => e.IsDead);

            _waves.CheckWaveEnd(_enemies);

            _previousMouse = mouse;
            _previousKeyboard = keyboard;
            base.Update(gameTime);
        }

        // Проверка, не уткнулся ли враг в башню
        private Tower CheckTowerCollision(Enemy enemy)
        {
            Point myTile = enemy.GetTile();
            if (!enemy.HasPath) return null;
            Point nextTile = enemy.Path[enemy.PathIndex];

            foreach (var tower in _towers)
            {
                if (tower.IsDestroyed) continue;
                int tx = (int)(tower.Position.X / 64);
                int ty = (int)(tower.Position.Y / 64);
                if ((tx == myTile.X && ty == myTile.Y) || (tx == nextTile.X && ty == nextTile.Y))
                    return tower;
            }
            return null;
        }

        private bool IsInsideGrid(Point tile)
        {
            return tile.X >= 0 && tile.X < _grid.Width && tile.Y >= 0 && tile.Y < _grid.Height;
        }

        private void HandleBuildClick(Point tile)
        {
            if (!IsInsideGrid(tile)) return;
            if (_grid.IsOccupied[tile.X, tile.Y]) return;

            Vector2 pos = new Vector2(tile.X * 64, tile.Y * 64);

            switch (_build.CurrentMode)
            {
                case BuildMode.Wall:
                    if (!_waves.CanBuildWall || Gold < 20) return;
                    Gold -= 20;
                    _grid.IsOccupied[tile.X, tile.Y] = true;
                    _walls.Add(new Wall(pos, _wallTex));
                    RecalculateAllPaths();
                    break;

                case BuildMode.Archer:
                    if (!_waves.CanPlaceArcher || Gold < 50) return;
                    Gold -= 50;
                    var groundSlot = new Wall(pos, _wallTex) { IsGroundSlot = true };
                    groundSlot.TryPlaceArcher(_archerTex);
                    _walls.Add(groundSlot);
                    _grid.IsOccupied[tile.X, tile.Y] = true;
                    RecalculateAllPaths();
                    break;

                case BuildMode.Tower:
                    if (!_waves.CanBuildTower || Gold < 100) return;
                    Gold -= 100;
                    _grid.IsOccupied[tile.X, tile.Y] = true;
                    _towers.Add(new Tower(pos, _towerTex));
                    RecalculateAllPaths();
                    break;
            }
        }

        private void HandlePlaceUnitClick(Point tile)
        {
            if (!IsInsideGrid(tile)) return;

            // Ищем стену
            foreach (var wall in _walls)
            {
                int wx = (int)(wall.Position.X / 64);
                int wy = (int)(wall.Position.Y / 64);
                if (wx == tile.X && wy == tile.Y)
                {
                    if (_build.CurrentMode == BuildMode.Archer && _waves.CanPlaceArcher && Gold >= 50)
                    {
                        if (wall.TryPlaceArcher(_archerTex)) Gold -= 50;
                    }
                    return;
                }
            }

            // Ищем башню
            foreach (var tower in _towers)
            {
                int tx = (int)(tower.Position.X / 64);
                int ty = (int)(tower.Position.Y / 64);
                if (tx == tile.X && ty == tile.Y)
                {
                    if (_build.CurrentMode == BuildMode.Archer && _waves.CanPlaceArcher && Gold >= 50)
                    {
                        if (tower.TryPlaceArcher(_archerTex)) Gold -= 50;
                    }
                    else if (_build.CurrentMode == BuildMode.Catapult && _waves.CanPlaceCatapult && Gold >= 150)
                    {
                        if (tower.TryPlaceCatapult(_catapultTex)) Gold -= 150;
                    }
                    return;
                }
            }
        }

        private void RecalculateAllPaths()
        {
            foreach (var enemy in _enemies)
            {
                if (enemy.IsDead) continue;
                Point enemyTile = enemy.GetTile();
                enemy.Path = Pathfinder.FindPath(enemyTile, _castleTile, _grid.IsOccupied, _grid.Width, _grid.Height);
                enemy.PathIndex = 0;
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();

            _castle.Draw(_spriteBatch);

            foreach (var wall in _walls)
            {
                wall.Draw(_spriteBatch);
                wall.ArcherOnWall?.Draw(_spriteBatch);
            }

            foreach (var tower in _towers)
            {
                tower.Draw(_spriteBatch);
                tower.ArcherOnTower?.Draw(_spriteBatch);
                tower.CatapultOnTower?.Draw(_spriteBatch);
            }

            foreach (var enemy in _enemies) enemy.Draw(_spriteBatch);
            foreach (var projectile in _projectiles) projectile.Draw(_spriteBatch);

            DrawUI();

            if (_gameOver)
            {
                _spriteBatch.Draw(_wallTex, new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height), Color.Black * 0.6f);
                string text = "ПОРАЖЕНИЕ!";
                Vector2 size = _font.MeasureString(text);
                _spriteBatch.DrawString(_font, text, new Vector2((GraphicsDevice.Viewport.Width - size.X) / 2, 200), Color.Red);
                string hint = "Нажми R для рестарта";
                Vector2 hintSize = _font.MeasureString(hint);
                _spriteBatch.DrawString(_font, hint, new Vector2((GraphicsDevice.Viewport.Width - hintSize.X) / 2, 260), Color.White);
            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }

        private void DrawUI()
        {
            string waveText = _waves.WaveInProgress
                ? $"Волна {_waves.CurrentWave} — врагов: {_waves.EnemiesAlive}/{_waves.EnemiesToSpawn}"
                : $"Волна {_waves.CurrentWave} завершена. ENTER — следующая";

            _spriteBatch.DrawString(_font, $"Золото: {Gold}", new Vector2(10, 10), Color.Gold);
            _spriteBatch.DrawString(_font, waveText, new Vector2(10, 40), Color.White);
            _spriteBatch.DrawString(_font, $"Замок: {_castle.Health}/{_castle.MaxHealth}", new Vector2(10, 70), Color.White);
            _spriteBatch.DrawString(_font, $"Режим: {_build.CurrentMode}", new Vector2(10, 100), Color.White);

            string hint = "[1] Стена (20)  [2] Лучник (50)";
            if (_waves.CanBuildTower) hint += "  [3] Башня (100)";
            if (_waves.CanPlaceCatapult) hint += "  [4] Катапульта (150)";
            _spriteBatch.DrawString(_font, hint, new Vector2(10, 130), Color.LightGray);
        }
    }
}