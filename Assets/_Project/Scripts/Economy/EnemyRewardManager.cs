using Enemies;
using UnityEngine;
using System.Collections.Generic;
using Zenject;

namespace Economy
{
    public class EnemyRewardManager : MonoBehaviour
    {
        [SerializeField] private int _coinReward = 20;

        private readonly HashSet<Enemy> _subscribedEnemies = new();

        private EnemySpawner _enemySpawner;
        private Bank _bank;

        private void OnEnable()
        {
            _enemySpawner.OnEnemySpawned += HandleEnemySpawned;
        }

        private void OnDisable()
        {
            _enemySpawner.OnEnemySpawned -= HandleEnemySpawned;

            foreach (Enemy enemy in _subscribedEnemies)
                enemy.OnDied -= HandleEnemyDied;

            _subscribedEnemies.Clear();
        }

        private void HandleEnemySpawned(Enemy enemy)
        {
            if(_subscribedEnemies.Add(enemy))
                enemy.OnDied += HandleEnemyDied;
        }

        private void HandleEnemyDied(Enemy enemy)
        {
            if (!_subscribedEnemies.Remove(enemy)) return;

            enemy.OnDied -= HandleEnemyDied;
            _bank.AddMoney(_coinReward);
        }

        [Inject]
        public void Construct(EnemySpawner enemySpawner, Bank bank)
        {
            _enemySpawner = enemySpawner;
            _bank = bank;
        }
    }
}