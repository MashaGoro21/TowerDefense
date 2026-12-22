using System;
using Models;
using Factories;
using GameSession;
using Castle;
using UnityEngine;
using UnityEngine.AI;
using Cysharp.Threading.Tasks;
using System.Threading;
using Zenject;

namespace Enemies
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Enemy : MonoBehaviour
    {
        private const string WALKING_PARAMETER = "IsWalking";
        private const string ATTACKING_PARAMETER = "IsAttacking";
        private const string DEATH_PARAMETER = "Die";

        public event Action<Enemy> OnDied;
        public event Action<Enemy> OnReadyToRelease;

        public bool IsDead => _healthModel.IsDead;

        [SerializeField] private float _maxHealth = 100f;
        [SerializeField] private float _attackDamage = 10f;
        [SerializeField] private float _attackInterval = 1.5f;
        [SerializeField] private float _attackDistance = 1f;
        [SerializeField] private GameObject _enemyHitEffect;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _deathReleaseDelay = 2f;

        private EffectFactory _effectFactory;
        private GameSessionManager _gameSessionManager;
        private Animator animator;
        private float _attackTimer;
        private NavMeshAgent _agent;
        private Transform _castleTarget;
        private Castle.CastleHealth _castleHealth;
        private HealthModel _healthModel;
        private bool _isPaused;
        private CancellationTokenSource _deathReleaseCts;

        private void Awake()
        {
            _healthModel = new HealthModel(_maxHealth);
            _healthModel.OnDied += Die;

            _agent = GetComponent<NavMeshAgent>();
            animator = GetComponentInChildren<Animator>();

            _agent.stoppingDistance = _attackDistance;
        }

        private void OnDestroy()
        {
            CancelDeathRelease();

            _healthModel.OnDied -= Die;
            _gameSessionManager.OnGameOver -= HandleGameOver;
        }

        private void Update()
        {
            if (IsDead || _isPaused) return;

            float distance = Vector3.Distance(transform.position, _castleTarget.position);
            if (distance <= _attackDistance)
            {
                _agent.isStopped = true;

                animator.SetBool(WALKING_PARAMETER, false);
                animator.SetBool(ATTACKING_PARAMETER, true);

                _attackTimer += Time.deltaTime;

                if (_attackTimer >= _attackInterval)
                {
                    AttackCastle();
                    _attackTimer = 0f;
                }
            }
            else
            {
                _agent.isStopped = false;

                animator.SetBool(WALKING_PARAMETER, true);
                animator.SetBool(ATTACKING_PARAMETER, false);

                _attackTimer = 0f;
            }
        }

        [Inject]
        public void Construct(
            CastleHealth castleHealth,
            GameSessionManager gameSessionManager,
            EffectFactory effectFactory)
        {
            _castleHealth = castleHealth;
            _castleTarget = castleHealth.transform;
            _gameSessionManager = gameSessionManager;
            _effectFactory = effectFactory;
        }

        public void OnSpawn()
        {
            _healthModel.Reset(_maxHealth);

            _attackTimer = 0f;
            _isPaused = false;

            animator.speed = 1f;
            animator.Rebind();
            animator.ResetTrigger(DEATH_PARAMETER);
            animator.SetBool(WALKING_PARAMETER, false);
            animator.SetBool(ATTACKING_PARAMETER, false);
            animator.Update(0f);

            _agent.ResetPath();
            _agent.isStopped = false;

            _gameSessionManager.OnGameOver += HandleGameOver;

            if (_gameSessionManager.IsGameOver)
            {
                HandleGameOver();
                return;
            }

            _agent.SetDestination(_castleTarget.position);
        }

        public void OnDespawn()
        {
            _isPaused = true;

            CancelDeathRelease();

            if (_agent.isOnNavMesh)
            {
                _agent.isStopped = true;
                _agent.ResetPath();
            }

            _gameSessionManager.OnGameOver -= HandleGameOver;
        }

        public void TakeDamage(float damage)
        {
            if (IsDead || damage <= 0f) return;

            _healthModel.TakeDamage(damage);
            _effectFactory.Play(_enemyHitEffect, _firePoint.position);
        }

        private void AttackCastle()
        {
            _castleHealth.TakeDamage(_attackDamage);
        }

        private void Die()
        {
            _agent.isStopped = true;
            _agent.ResetPath();

            OnDied?.Invoke(this);

            animator.SetBool(WALKING_PARAMETER, false);
            animator.SetBool(ATTACKING_PARAMETER, false);
            animator.SetTrigger(DEATH_PARAMETER);

            _deathReleaseCts = new CancellationTokenSource();
            ReleaseAfterDeathAsync(_deathReleaseCts.Token).Forget();
        }

        private async UniTask ReleaseAfterDeathAsync(CancellationToken cancellationToken)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(_deathReleaseDelay), cancellationToken: cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();
            OnReadyToRelease?.Invoke(this);
        }

        private void CancelDeathRelease()
        {
            if (_deathReleaseCts == null) return;

            _deathReleaseCts.Cancel();
            _deathReleaseCts.Dispose();
            _deathReleaseCts = null;
        }

        private void HandleGameOver()
        {
            _isPaused = true;
            _agent.isStopped = true;
            animator.SetBool(WALKING_PARAMETER, false);
            animator.SetBool(ATTACKING_PARAMETER, false);
            animator.speed = 0f;
        }
    }
}