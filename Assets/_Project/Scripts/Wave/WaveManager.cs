using Models;
using System;
using System.Threading;
using Cysharp.Threading.Tasks;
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
        private WaveModel _model;
        private CancellationTokenSource _wavesCts;

        private void Awake()
        {
            _model = new WaveModel(_enemiesPerWave);
        }

        private void Start()
        {
            if(!_enemySpawner.ValidateSpawnPositions())
            {
                Debug.LogError("waves cannot start: invalid spawn positions.", this);
                return;
            }

            _wavesCts = new CancellationTokenSource();

            PlayWavesAsync(_wavesCts.Token).Forget();
        }

        private void OnDisable()
        {
            CancelWaves();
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
            CancelWaves();
            ClearEnemySubscriptions();

            IsBetweenWaves = false;
            TimeUntilNextWave = 0f;
            OnNextWaveTimerChanged?.Invoke();
        }

        private async UniTask PlayWavesAsync(CancellationToken cancellationToken)
        {
            for(int i = 0; i < _model.TotalWaves; i++)
            {
                _model.StartWave(i);

                OnWaveChanged?.Invoke();
                OnEnemiesChanged?.Invoke();

                while (EnemiesSpawned < EnemiesInWave)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    Enemy enemy = _enemySpawner.SpawnEnemy();
                    if (_subscribedEnemies.Add(enemy))
                    {
                        enemy.OnDied += OnEnemyDied;
                    }
                    _model.RegisterEnemySpawn();

                    await UniTask.Delay(TimeSpan.FromSeconds(_spawnInterval), cancellationToken: cancellationToken);
                }

                await UniTask.WaitUntil(() => _model.IsWaveCompleted, cancellationToken: cancellationToken);
                
                _model.CompleteWave();

                if(i < _model.TotalWaves - 1)
                {
                    IsBetweenWaves = true;
                    TimeUntilNextWave = _timeBetweenWaves;

                    while(TimeUntilNextWave > 0f)
                    {
                        TimeUntilNextWave -= Time.deltaTime;
                        OnNextWaveTimerChanged?.Invoke();

                        await UniTask.NextFrame(cancellationToken: cancellationToken);
                    }

                    TimeUntilNextWave = 0f;
                    IsBetweenWaves = false;

                    OnNextWaveTimerChanged?.Invoke();
                }
            }

            cancellationToken.ThrowIfCancellationRequested();

            OnAllWavesCompleted?.Invoke();
        }

        private void CancelWaves()
        {
            if (_wavesCts == null) return;

            _wavesCts.Cancel();
            _wavesCts.Dispose();
            _wavesCts = null;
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