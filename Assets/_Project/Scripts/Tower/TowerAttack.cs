using UnityEngine;
using Factories;
using Enemies;
using Config;
using Zenject;

namespace Towers
{
    public class TowerAttack : MonoBehaviour
    {
        [SerializeField] private GameObject _shootEffect;
        [SerializeField] private Transform _firePoint;

        private TowerConfig _config;
        private float _attackTimer;
        private Enemy _currentTarget;
        private EnemyRegistry _enemyRegistry;
        private EffectFactory _effectFactory;
        private bool _isPaused;

        private void Update()
        {
            if (_config == null || _isPaused) return;

            FindNearestEnemy();

            if (_currentTarget == null) return;

            _attackTimer -= Time.deltaTime;

            if (_attackTimer <= 0f)
            {
                AttackEnemy();
                _attackTimer = _config.AttackInterval;
            }
        }

        [Inject]
        public void Construct(TowerConfig config, EnemyRegistry enemyRegistry, EffectFactory effectFactory)
        {
            _config = config;
            _enemyRegistry = enemyRegistry;
            _effectFactory = effectFactory;
            _attackTimer = 0f;
        }

        public void StopAttack()
        {
            _isPaused = true;
            _currentTarget = null;
        }

        private void FindNearestEnemy()
        {
            _currentTarget = null;

            if (_enemyRegistry == null) return;

            float nearestDistance = _config.AttackRange;

            foreach (Enemies.Enemy enemy in _enemyRegistry.Enemies)
            {
                if (enemy == null || enemy.IsDead) continue;

                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance <= nearestDistance)
                {
                    nearestDistance = distance;
                    _currentTarget = enemy;
                }
            }
        }

        private void AttackEnemy()
        {
            if (_currentTarget == null || _currentTarget.IsDead) return;

            _effectFactory.Play(_shootEffect, _firePoint.position);
            _currentTarget.TakeDamage(_config.AttackDamage);
        }
    }
}