using System;
using Factories;
using UnityEngine;
using UnityEngine.AI;
using Zenject;
using Random = UnityEngine.Random;

namespace Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        public event Action<Enemy> OnEnemySpawned;

        [SerializeField] private Transform[] _spawnPoints;
        [SerializeField] private float _spawnValidationStep = 0.25f;
        [SerializeField] private float _maxSpawnOffset = 0.1f;

        private EnemyFactory _enemyFactory;
        private EnemyRegistry _enemyRegistry;

        [Inject]
        public void Construct(EnemyFactory enemyFactory, EnemyRegistry enemyRegistry)
        {
            _enemyFactory = enemyFactory;
            _enemyRegistry = enemyRegistry;
        }

        public Enemy SpawnEnemy()
        {
            int index = Random.Range(0, _spawnPoints.Length);

            Transform pointA = _spawnPoints[index];
            Transform pointB = _spawnPoints[(index + 1) % _spawnPoints.Length];

            Vector3 position = Vector3.Lerp(pointA.position, pointB.position, Random.value);

            if (!NavMesh.SamplePosition(position, out NavMeshHit hit, _maxSpawnOffset, NavMesh.AllAreas))
                throw new InvalidOperationException("Enemy spawn position is outside NavMesh.");

            Enemy enemy = _enemyFactory.Create(hit.position);
            _enemyRegistry.RegisterEnemy(enemy);
            OnEnemySpawned?.Invoke(enemy);

            return enemy;
        }

        public bool ValidateSpawnPositions()
        {
            if (_spawnPoints == null || _spawnPoints.Length < 2) return false;
            if (_spawnValidationStep <= 0f || _maxSpawnOffset <= 0f) return false;

            for (int index = 0; index < _spawnPoints.Length; index++)
            {
                Transform pointA = _spawnPoints[index];
                Transform pointB = _spawnPoints[(index + 1) % _spawnPoints.Length];

                float distance = Vector3.Distance(pointA.position, pointB.position);

                int steps = Mathf.Max(1, Mathf.CeilToInt(distance / _spawnValidationStep));

                for (int step = 0; step <= steps; step++)
                {
                    float t = (float)step / steps;
                    Vector3 position = Vector3.Lerp(pointA.position, pointB.position, t);

                    if (!NavMesh.SamplePosition(position, out NavMeshHit hit, _maxSpawnOffset, NavMesh.AllAreas))
                        return false;
                }
            }

            return true;
        }

        public void UnregisterEnemy(Enemy enemy)
        {
            _enemyRegistry.UnregisterEnemy(enemy);
        }
    }
}