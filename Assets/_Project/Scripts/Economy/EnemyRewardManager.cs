using Enemies;
using UnityEngine;
using Zenject;

namespace Economy
{
    public class EnemyRewardManager : MonoBehaviour
    {
        [SerializeField] private int _coinReward = 20;

        private EnemySpawner _enemySpawner;
        private Bank _bank;

        private void OnEnable()
        {
            _enemySpawner.OnEnemySpawned += HandleEnemySpawned;
        }

        private void OnDisable()
        {
            _enemySpawner.OnEnemySpawned -= HandleEnemySpawned;
        }

        private void HandleEnemySpawned(Enemy enemy)
        {
            enemy.OnDied += HandleEnemyDied;
        }

        private void HandleEnemyDied(Enemy enemy)
        {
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