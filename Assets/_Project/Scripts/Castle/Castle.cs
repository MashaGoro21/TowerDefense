using UnityEngine;
using Models;
using Factories;
using Enemies;
using Config;
using Zenject;

namespace Castle
{
    [RequireComponent(typeof(CastleHealth))]
    public class Castle : MonoBehaviour
    {
        public float AttackInterval => _attackModel.AttackInterval;
        public float AttackDamage => _attackModel.AttackDamage;
        
        [SerializeField] private GameObject _shootEffect;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _minAttackInterval = 0.1f;

        private EnemyRegistry _enemyRegistry;
        private EffectFactory _effectFactory;
        private CastleConfig _config;
        private float _attackTimer;
        private Enemy _currentTarget;
        private CastleHealth _castleHealth;
        private CastleAttackModel _attackModel;
        private bool _isPaused;

        private void Awake()
        {
            _attackModel = new CastleAttackModel(_config.AttackDamage, _config.AttackInterval, _minAttackInterval);
        }

        private void Update()
        {
            if (_castleHealth == null || _castleHealth.IsDestroyed || _isPaused) return;

            FindNearestEnemy();

            _attackTimer -= Time.deltaTime;

            if (_attackTimer <= 0f)
            {
                AttackEnemy();
                _attackTimer = AttackInterval;
            }
        }

        [Inject]
        public void Construct(
            EffectFactory effectFactory, 
            EnemyRegistry enemyRegistry, 
            CastleHealth castleHealth, 
            CastleConfig config)
        {
            _effectFactory = effectFactory;
            _enemyRegistry = enemyRegistry;
            _castleHealth = castleHealth;
            _config = config;
        }

        public void UpgradeAttackSpeed(float amount)
        {
            _attackModel.UpgradeAttackSpeed(amount);
        }

        public void UpgradeDamage(float amount)
        {
            _attackModel.UpgradeDamage(amount);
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
                if (enemy.IsDead) continue;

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
            _currentTarget.TakeDamage(AttackDamage);
        }
    }
}