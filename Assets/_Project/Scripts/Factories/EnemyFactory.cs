using Enemies;
using Castle;
using GameSession;
using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

namespace Factories
{
    public class EnemyFactory : MonoBehaviour
    {
        [SerializeField] private Enemy _enemyPrefab;
        [SerializeField] private CastleHealth _castleHealth;
        [SerializeField] private EffectFactory _effectFactory;
        [SerializeField] private Transform _castleTarget;
        [SerializeField] private GameSessionManager _gameSessionManager;
        [SerializeField] private int _initialPoolSize = 15;
        [SerializeField] private int _maxPoolSize = 30;

        private ObjectPool<Enemy> _pool;
        private Transform _poolContainer;

        private void Awake()
        {
            GameObject container = new GameObject("EnemyPool");
            container.transform.SetParent(transform);
            container.SetActive(false);

            _poolContainer = container.transform;

            _pool = new ObjectPool<Enemy>(
                CreateEnemy, 
                null, 
                OnReleaseEnemy, 
                OnDestroyEnemy, 
                true, 
                _initialPoolSize, 
                _maxPoolSize);

            PrewarmPool();
        }

        private void OnDestroy()
        {
            _pool?.Dispose();
        }

        private Enemy CreateEnemy()
        {
            Enemy enemy = Instantiate(_enemyPrefab, _poolContainer);
            enemy.gameObject.SetActive(false);
            enemy.Initialize(_castleHealth, _castleTarget, _gameSessionManager, _effectFactory);
            enemy.OnReadyToRelease += Release;

            return enemy;
        }

        private void Release(Enemy enemy)
        {
            _pool.Release(enemy);
        }

        private void OnReleaseEnemy(Enemy enemy)
        {
            if (enemy.gameObject.activeSelf)
                enemy.OnDespawn();

            enemy.gameObject.SetActive(false);
            enemy.transform.SetParent(_poolContainer);
        }

        private void OnDestroyEnemy(Enemy enemy)
        {
            enemy.OnReadyToRelease -= Release;
            Destroy(enemy.gameObject);
        }

        private void PrewarmPool()
        {
            List<Enemy> enemies = new List<Enemy>(_initialPoolSize);

            for (int i = 0; i < _initialPoolSize; i++)
            {
                enemies.Add(_pool.Get());
            }

            foreach (Enemy enemy in enemies)
            {
                _pool.Release(enemy);
            }
        }

        public Enemy Create(Vector3 position)
        {
            Enemy enemy = _pool.Get();

            enemy.transform.SetParent(transform);
            enemy.transform.SetPositionAndRotation(position, Quaternion.identity);

            enemy.gameObject.SetActive(true);
            enemy.OnSpawn();

            return enemy;
        }
    }
}