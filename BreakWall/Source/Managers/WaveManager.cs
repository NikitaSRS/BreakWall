using System.Collections.Generic;
using BreakWall.Source.Enemies;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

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

        // === ПРОГРЕССИЯ ===
        // Стена и лучник доступны С САМОГО НАЧАЛА — иначе софтлок
        public bool CanBuildWall => true;
        public bool CanPlaceArcher => true;
        public bool CanBuildTower => CurrentWave >= 3;
        public bool CanPlaceCatapult => CurrentWave >= 5;

        public void StartNextWave()
        {
            CurrentWave++;
            WaveInProgress = true;
            EnemiesSpawned = 0;
            EnemiesToSpawn = 3 + CurrentWave * 2;
            SpawnTimer = 0f;
        }

        public bool ShouldSpawnEnemy(GameTime gameTime)
        {
            if (!WaveInProgress || EnemiesSpawned >= EnemiesToSpawn) return false;
            SpawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (SpawnTimer >= SpawnInterval)
            {
                SpawnTimer = 0f;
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
            if (EnemiesSpawned >= EnemiesToSpawn && EnemiesAlive == 0)
                WaveInProgress = false;
        }
    }
}
