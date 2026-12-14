using BreakWall.Source.Buildings;
using BreakWall.Source.Core;
using BreakWall.Source.Enemies;
using BreakWall.Source.Managers;
using BreakWall.Source.Projectiles;
using BreakWall.Source.UI;
using BreakWall.Source.Units;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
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
        private List<WorkerUnit> _workerUnits = new List<WorkerUnit>();
        private List<Construction> _constructions = new List<Construction>();
        private List<AlliedUnit> _allies = new List<AlliedUnit>();
        private Texture2D _allyTex;
        private List<Projectile> _projectiles = new List<Projectile>();
        private List<ProductionBuilding> _productionBuildings = new List<ProductionBuilding>();
        private SubWindow _subWindow;
        private Texture2D _barracksTex, _arsenalTex, _engineeringTex;

        private WaveManager _waves = new WaveManager();
        private BuildManager _build = new BuildManager();

        private Texture2D _castleTex, _wallTex, _towerTex, _enemyTex, _archerTex, _catapultTex, _projectileTex;
        private SpriteFont _font;

        private MouseState _previousMouse;
        private KeyboardState _previousKeyboard;

        public int Gold = 1500;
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
            _graphics.PreferredBackBufferWidth = 1024;
            _graphics.PreferredBackBufferHeight = 768;
            _graphics.ApplyChanges();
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
            Gold = 1500;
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
            _allyTex = MakePixel(Color.LightBlue);
            _archerTex = MakePixel(Color.LimeGreen);
            _catapultTex = MakePixel(Color.SaddleBrown);
            _projectileTex = MakePixel(Color.Yellow);
            _barracksTex = MakePixel(Color.Brown);
            _arsenalTex = MakePixel(Color.DarkGoldenrod);
            _engineeringTex = MakePixel(Color.DarkSlateBlue);
            _subWindow = new SubWindow(_wallTex, _font);

            _font = Content.Load<SpriteFont>("DefaultFont");

            Vector2 castlePos = new Vector2(_castleTile.X * 64, _castleTile.Y * 64);
            _castle = new Castle(castlePos, _castleTex);
        }

        private bool TryStartConstruction(Point tile, Vector2 pos, float buildTime, System.Action onComplete)
        {
            if (_castle.BuildersAvailable <= 0) return false; // нет свободных строителей
            if (_grid.IsOccupied[tile.X, tile.Y]) return false;

            _castle.BuildersAvailable--;
            _grid.IsOccupied[tile.X, tile.Y] = true;
            _constructions.Add(new Construction(pos, tile, buildTime, _wallTex) { OnComplete = onComplete });
            return true;
        }

        private Texture2D MakePixel(Color color)
        {
            var tex = new Texture2D(GraphicsDevice, 1, 1);
            tex.SetData(new[] { color });
            return tex;
        }

        private void TrySpawnAlly(AllyType type)
        {
            int cost = type == AllyType.Cavalry ? 80 : 40;
            if (Gold < cost) return;
            Gold -= cost;
            var ally = AlliedUnit.Create(type, new Vector2(400, 400), _allyTex);
            _allies.Add(ally);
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

            if (_subWindow.Update(mouse, _previousMouse))
            {
                // клик по кнопке обработан — не обрабатываем постройку в этом кадре
                _previousMouse = mouse;
                _previousKeyboard = keyboard;
                return;
            }

            if (keyboard.IsKeyDown(Keys.D1)) _build.SelectMode(BuildMode.Wall, _waves);
            if (keyboard.IsKeyDown(Keys.D2)) _build.SelectMode(BuildMode.Archer, _waves);
            if (keyboard.IsKeyDown(Keys.D3)) _build.SelectMode(BuildMode.Tower, _waves);
            if (keyboard.IsKeyDown(Keys.D4)) _build.SelectMode(BuildMode.Catapult, _waves);
            if (keyboard.IsKeyDown(Keys.D5)) _build.SelectMode(BuildMode.Barracks, _waves);
            if (keyboard.IsKeyDown(Keys.D6)) _build.SelectMode(BuildMode.Arsenal, _waves);
            if (keyboard.IsKeyDown(Keys.D7)) _build.SelectMode(BuildMode.Engineering, _waves);
            if (keyboard.IsKeyDown(Keys.X)) _build.SelectMode(BuildMode.Demolish, _waves);
            if (keyboard.IsKeyDown(Keys.F)) _build.SelectMode(BuildMode.Repair, _waves);

            if (keyboard.IsKeyDown(Keys.Enter) && _previousKeyboard.IsKeyUp(Keys.Enter) && !_waves.WaveInProgress)
                _waves.StartNextWave();

            if (keyboard.IsKeyDown(Keys.D5)) TrySpawnAlly(AllyType.Cavalry);
            if (keyboard.IsKeyDown(Keys.D6)) TrySpawnAlly(AllyType.Squad);
            // ЛКМ — постройка ИЛИ открытие суб-окна
            if (mouse.LeftButton == ButtonState.Pressed && _previousMouse.LeftButton == ButtonState.Released)
            {
                Point tile = _grid.GetTileFromPosition(new Vector2(mouse.X, mouse.Y));

                // Если не в режиме строительства — проверяем клик по производственной постройке
                if (_build.CurrentMode == BuildMode.None || _build.CurrentMode == BuildMode.Archer || _build.CurrentMode == BuildMode.Catapult)
                {
                    foreach (var pb in _productionBuildings)
                    {
                        Rectangle rect = new Rectangle((int)pb.Position.X, (int)pb.Position.Y, 64, 64);
                        if (rect.Contains(mouse.Position))
                        {
                            _subWindow.Open(pb, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
                            _previousMouse = mouse;
                            _previousKeyboard = keyboard;
                            return;
                        }
                    }
                }

                if (IsInsideGrid(tile)) HandleBuildClick(tile);
            }
            // Спавн врагов:
            if (_waves.ShouldSpawnEnemy(gameTime, out EnemyType nextType))
            {
                var enemy = Enemy.Create(nextType, new Vector2(0, 0), _castle.Position, _enemyTex);
                if (!enemy.CanFly)
                    enemy.Path = Pathfinder.FindPath(new Point(0, 0), _castleTile, _grid.IsOccupied, _grid.Width, _grid.Height);
                _enemies.Add(enemy);
                _waves.EnemiesAlive++;
            }

            // Враги:
            foreach (var enemy in _enemies)
            {
                if (enemy.IsDead) continue;
                Point enemyTile = enemy.GetTile();

                // Дошёл до замка
                if (Vector2.Distance(enemy.Position, _castle.Position) < 50f)
                {
                    enemy.AttackCastle(_castle, gameTime);
                    continue;
                }

                // Летающие просто идут к замку
                if (enemy.CanFly)
                {
                    enemy.Update(gameTime);
                    continue;
                }

                // Столкновение с постройками
                IDamageable target = enemy.CheckCollision(_walls, _towers);
                if (target != null)
                {
                    // Для AoE — собираем все цели в радиусе
                    if (enemy.IsAoE)
                    {
                        var allTargets = new List<IDamageable>();
                        allTargets.AddRange(_walls);
                        allTargets.AddRange(_towers);
                        enemy.Attack(target, gameTime, allTargets);
                    }
                    else
                    {
                        enemy.Attack(target, gameTime, new List<IDamageable>());
                    }
                    continue;
                }

                enemy.Update(gameTime);
            }

            // Союзники:
            foreach (var ally in _allies)
            {
                if (ally.IsDead) continue;
                ally.Update(gameTime, _enemies);
            }

            // Выделение союзников ЛКМ (если не в режиме постройки)
            if (mouse.LeftButton == ButtonState.Pressed && _previousMouse.LeftButton == ButtonState.Released)
            {
                // ... существующая логика постройки ...
                // Плюс выделение союзников:
                foreach (var ally in _allies)
                {
                    Rectangle allyRect = new Rectangle((int)ally.Position.X, (int)ally.Position.Y, 36, 36);
                    if (allyRect.Contains(mouse.Position))
                    {
                        ally.IsSelected = true;
                    }
                    else if (!keyboard.IsKeyDown(Keys.LeftShift))
                    {
                        ally.IsSelected = false;
                    }
                }
            }

            for (int i = _constructions.Count - 1; i >= 0; i--)
            {
                _constructions[i].Update(gameTime, _castle.BuilderSpeed);
                if (_constructions[i].IsDone)
                {
                    _constructions[i].OnComplete?.Invoke();
                    _castle.BuildersAvailable++;
                    _constructions.RemoveAt(i);
                }
            }

            // Отправка союзников ПКМ
            if (mouse.RightButton == ButtonState.Pressed && _previousMouse.RightButton == ButtonState.Released)
            {
                Vector2 target = new Vector2(mouse.X, mouse.Y);
                foreach (var ally in _allies)
                {
                    if (ally.IsSelected)
                        ally.SetMoveTarget(target);
                }
            }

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

            if (_waves.ShouldSpawnEnemy(gameTime, out nextType))
            {
                var enemy = Enemy.Create(nextType, new Vector2(0, 0), _castle.Position, _enemyTex);
                if (!enemy.CanFly)
                    enemy.Path = Pathfinder.FindPath(new Point(0, 0), _castleTile, _grid.IsOccupied, _grid.Width, _grid.Height);
                _enemies.Add(enemy);
                _waves.EnemiesAlive++;
            }

            // Враги
            foreach (var enemy in _enemies)
            {
                if (enemy.IsDead) continue;
                Point enemyTile = enemy.GetTile();

                if (Vector2.Distance(enemy.Position, _castle.Position) < 50f)
                {
                    enemy.AttackCastle(_castle, gameTime);
                    continue;
                }
                IDamageable target = enemy.CheckCollision(_walls, _towers);
                if (target != null)
                {
                    if (enemy.IsAoE)
                    {
                        var allTargets = new List<IDamageable>();
                        allTargets.AddRange(_walls);
                        allTargets.AddRange(_towers);
                        enemy.Attack(target, gameTime, allTargets);
                    }
                    else
                    {
                        enemy.Attack(target, gameTime, new List<IDamageable>());
                    }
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
            _castle.Update(gameTime);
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
            foreach (var pb in _productionBuildings)
            {
                pb.Update(gameTime);

                // Если производство завершено — создаём юнита рядом
                if (pb.CurrentProduction != null && pb.ProductionProgress >= 1f)
                {
                    var unit = pb.CurrentProduction.Value;
                    pb.ClearProduction();

                    Vector2 spawnPos = pb.Position + new Vector2(64, 0); // справа от постройки
                    var worker = new WorkerUnit(spawnPos, _allyTex, (WorkerUnit.UnitKind)(int)unit);
                    _workerUnits.Add(worker);
                }
            }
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

            // === СНОС ===
            if (_build.CurrentMode == BuildMode.Demolish)
            {
                // Стена
                for (int i = _walls.Count - 1; i >= 0; i--)
                {
                    int wx = (int)(_walls[i].Position.X / 64);
                    int wy = (int)(_walls[i].Position.Y / 64);
                    if (wx == tile.X && wy == tile.Y)
                    {
                        _grid.IsOccupied[wx, wy] = false;
                        Gold += _walls[i].IsGroundSlot ? 25 : 10; // возврат 50%
                        _walls.RemoveAt(i);
                        RecalculateAllPaths();
                        return;
                    }
                }
                // Башня
                for (int i = _towers.Count - 1; i >= 0; i--)
                {
                    int tx = (int)(_towers[i].Position.X / 64);
                    int ty = (int)(_towers[i].Position.Y / 64);
                    if (tx == tile.X && ty == tile.Y)
                    {
                        _grid.IsOccupied[tx, ty] = false;
                        Gold += 50; // возврат 50% от 100
                        _towers.RemoveAt(i);
                        RecalculateAllPaths();
                        return;
                    }
                }
                return;
            }

            // === РЕМОНТ ===
            if (_build.CurrentMode == BuildMode.Repair)
            {
                // Стена
                foreach (var wall in _walls)
                {
                    int wx = (int)(wall.Position.X / 64);
                    int wy = (int)(wall.Position.Y / 64);
                    if (wx == tile.X && wy == tile.Y && wall.Health < wall.MaxHealth)
                    {
                        int missing = wall.MaxHealth - wall.Health;
                        int cost = (int)(missing * 0.1f);
                        if (Gold >= cost)
                        {
                            Gold -= cost;
                            wall.Health = wall.MaxHealth;
                        }
                        return;
                    }
                }
                // Башня
                foreach (var tower in _towers)
                {
                    int tx = (int)(tower.Position.X / 64);
                    int ty = (int)(tower.Position.Y / 64);
                    if (tx == tile.X && ty == tile.Y && tower.Health < tower.MaxHealth)
                    {
                        int missing = tower.MaxHealth - tower.Health;
                        int cost = (int)(missing * 0.1f);
                        if (Gold >= cost)
                        {
                            Gold -= cost;
                            tower.Health = tower.MaxHealth;
                        }
                        return;
                    }
                }
                return;
            }

            // === ПОСТРОЙКА ===
            if (_grid.IsOccupied[tile.X, tile.Y]) return;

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
                // В HandleBuildClick — добавляем три новых случая:
                case BuildMode.Barracks:
                    if (Gold < 80) return;
                    Gold -= 80;
                    _grid.IsOccupied[tile.X, tile.Y] = true;
                    _productionBuildings.Add(new ProductionBuilding(pos, _barracksTex, "Казарма", ProducedUnit.Archer, ProducedUnit.Squad));
                    RecalculateAllPaths();
                    break;

                case BuildMode.Arsenal:
                    if (Gold < 120) return;
                    Gold -= 120;
                    _grid.IsOccupied[tile.X, tile.Y] = true;
                    _productionBuildings.Add(new ProductionBuilding(pos, _arsenalTex, "Арсенал", ProducedUnit.Cavalry));
                    RecalculateAllPaths();
                    break;

                case BuildMode.Engineering:
                    if (Gold < 150) return;
                    Gold -= 150;
                    _grid.IsOccupied[tile.X, tile.Y] = true;
                    _productionBuildings.Add(new ProductionBuilding(pos, _engineeringTex, "Инженерная", ProducedUnit.Catapult));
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

            string hint = "[1] Стена (20)  [2] Лучник (50)  [X] Снос  [F] Ремонт";
            if (_waves.CanBuildTower) hint += "  [3] Башня (100)";
            if (_waves.CanPlaceCatapult) hint += "  [4] Катапульта (150)";
            _spriteBatch.DrawString(_font, hint, new Vector2(10, 130), Color.LightGray);
        }
    }
}