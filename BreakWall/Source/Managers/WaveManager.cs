using BreakWall.Source.Core;
using BreakWall.Source.Enemies;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace BreakWall.Source.Managers
{
    public class WaveManager
    {
        public int CurrentWave = 0;
        public int EnemiesAlive = 0;
        public bool WaveInProgress = false;
        public float SpawnTimer = 0f;
        public float SpawnInterval = 1.0f;
        public int EnemiesToSpawn = 0;
        public int EnemiesSpawned = 0;

        // Очередь типов врагов для текущей волны
        private Queue<EnemyType> _spawnQueue = new Queue<EnemyType>();

        public bool CanBuildWall => true;
        public bool CanPlaceArcher => true;
        public bool CanBuildTower => CurrentWave >= 3;
        public bool CanPlaceCatapult => CurrentWave >= 5;

        public float TimeBetweenWaves = 15f;
        public float WaveTimer = 0f;
        public bool WaitingForNextWave = true;

        public Point NextSpawnPoint; // клетка, откуда пойдёт следующая волна

        public void Update(GameTime gameTime)
        {
            if (!WaveInProgress)
            {
                WaveTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (WaveTimer >= TimeBetweenWaves)
                {
                    StartNextWave();
                }
            }
        }

        public void StartNextWave()
        {
            CurrentWave++;
            WaveInProgress = true;
            EnemiesSpawned = 0;
            SpawnTimer = 0f;
            _spawnQueue.Clear();

            // Формируем очередь врагов
            BuildWaveQueue();

            EnemiesToSpawn = _spawnQueue.Count;


        }

        private void BuildWaveQueue()
        {
            int w = CurrentWave;

            // Базовые — всегда
            int basicCount = 3 + w;
            for (int i = 0; i < basicCount; i++) _spawnQueue.Enqueue(EnemyType.Basic);

            // Быстрые — с волны 3
            if (w >= 3)
                for (int i = 0; i < w - 2; i++) _spawnQueue.Enqueue(EnemyType.Fast);

            // Летающие — с волны 4
            if (w >= 4)
                for (int i = 0; i < w - 3; i++) _spawnQueue.Enqueue(EnemyType.Flyer);

            // Танк — с волны 5, один каждые 3 волны
            if (w >= 5 && w % 3 == 2)
                _spawnQueue.Enqueue(EnemyType.Tank);

            // Разрушитель — с волны 7, один каждые 4 волны
            if (w >= 7 && w % 4 == 3)
                _spawnQueue.Enqueue(EnemyType.Destroyer);

            // Босс — каждые 10 волн
            if (w % 10 == 0)
                _spawnQueue.Enqueue(EnemyType.Boss);
        }

        public bool ShouldSpawnEnemy(GameTime gameTime, out EnemyType nextType)
        {
            nextType = EnemyType.Basic;
            if (!WaveInProgress || _spawnQueue.Count == 0) return false;

            SpawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (SpawnTimer >= SpawnInterval)
            {
                SpawnTimer = 0f;
                nextType = _spawnQueue.Dequeue();
                EnemiesSpawned++;
                return true;
            }
            return false;
        }

        public void OnEnemyKilled() => EnemiesAlive--;

        public void CheckWaveEnd(List<Enemy> enemies)
        {
            if (!WaveInProgress) return;
            EnemiesAlive = 0;
            foreach (var e in enemies) if (!e.IsDead) EnemiesAlive++;
            if (_spawnQueue.Count == 0 && EnemiesAlive == 0)
                WaveInProgress = false;
        }
    }
}