using Models;
using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Zenject;

namespace Enemies
{
    public class WaveManager : MonoBehaviour
    {
        public event Action OnWaveChanged;
        public event Action OnEnemiesChanged;
        public event Action OnNextWaveTimerChanged;
        public event Action OnAllWavesCompleted;

        public int CurrentWave => _model.CurrentWave;
        public int TotalWaves => _model.TotalWaves;
        public int EnemiesKilled => _model.EnemiesKilled;
        public int EnemiesInWave => _model.EnemiesInWave;
        public int EnemiesSpawned => _model.EnemiesSpawned;
        public int TotalEnemiesKilled => _model.TotalEnemiesKilled;
        public int WavesCompleted => _model.WavesCompleted;
        public bool IsBetweenWaves { get; private set; }
        public float TimeUntilNextWave { get; private set; }

        [SerializeField] private int[] _enemiesPerWave = { 5, 10, 15 };
        [SerializeField] private float _spawnInterval = 2f;
        [SerializeField] private float _timeBetweenWaves = 10f;

        private readonly HashSet<Enemy> _subscribedEnemies = new();

        private EnemySpawner _enemySpawner;
        private WaitForSeconds _spawnWait;
        private WaveModel _model;

        private void Awake()
        {
            _model = new WaveModel(_enemiesPerWave);
            _spawnWait = new WaitForSeconds(_spawnInterval);
        }

        private void Start()
        {
            if(!_enemySpawner.ValidateSpawnPositions())
            {
                Debug.LogError("waves cannot start: invalid spawn positions.", this);
                return;
            }

            StartCoroutine(PlayWaves());
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            ClearEnemySubscriptions();
        }

        [Inject]
        public void Construct(EnemySpawner enemySpawner)
        {
            _enemySpawner = enemySpawner;
        }

        public void RegisterEnemyDeath()
        {
            _model.RegisterEnemyDeath();
            OnEnemiesChanged?.Invoke();
        }

        public void StopWaves()
        {
            StopAllCoroutines();
            ClearEnemySubscriptions();

            IsBetweenWaves = false;
            TimeUntilNextWave = 0f;
            OnNextWaveTimerChanged?.Invoke();
        }

        private IEnumerator PlayWaves()
        {
            for (int i = 0; i < _model.TotalWaves; i++)
            {
                _model.StartWave(i);
                
                OnWaveChanged?.Invoke();
                OnEnemiesChanged?.Invoke();

                while (EnemiesSpawned < EnemiesInWave)
                {
                    Enemy enemy = _enemySpawner.SpawnEnemy();
                    if(_subscribedEnemies.Add(enemy))
                        enemy.OnDied += OnEnemyDied;
                    _model.RegisterEnemySpawn();

                    yield return _spawnWait;
                }

                yield return new WaitUntil(() => _model.IsWaveCompleted);
                
                _model.CompleteWave();

                if (i < _model.TotalWaves - 1)
                {
                    IsBetweenWaves = true;
                    TimeUntilNextWave = _timeBetweenWaves;

                    while (TimeUntilNextWave > 0f)
                    {
                        TimeUntilNextWave -= Time.deltaTime;
                        OnNextWaveTimerChanged?.Invoke();

                        yield return null;
                    }

                    TimeUntilNextWave = 0f;
                    IsBetweenWaves = false;
                    OnNextWaveTimerChanged?.Invoke();
                }
            }

            OnAllWavesCompleted?.Invoke();
        }

        private void OnEnemyDied(Enemy enemy)
        {
            if (!_subscribedEnemies.Remove(enemy)) return;

            enemy.OnDied -= OnEnemyDied;
            _enemySpawner.UnregisterEnemy(enemy);
            RegisterEnemyDeath();
        }

        private void ClearEnemySubscriptions()
        {
            foreach (Enemy enemy in _subscribedEnemies)
                enemy.OnDied -= OnEnemyDied;

            _subscribedEnemies.Clear();
        }
    }
}