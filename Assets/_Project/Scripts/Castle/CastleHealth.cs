using Models;
using System;
using Factories;
using Config;
using UnityEngine;
using Zenject;

namespace Castle
{
    public class CastleHealth : MonoBehaviour
    {
        public event Action OnHealthChanged;
        public event Action OnDestroyed;

        public float MaxHealth => _healthModel.MaxHealth;
        public float CurrentHealth => _healthModel.CurrentHealth;
        public bool IsDestroyed => _healthModel.IsDead;

        [SerializeField] private GameObject _castleHitEffect;

        private CastleConfig _config;
        private EffectFactory _effectFactory;
        private HealthModel _healthModel;

        private void Awake()
        {
            _healthModel = new HealthModel(_config.Health);

            _healthModel.OnHealthChanged += HandleHealthChanged;
            _healthModel.OnDied += HandleDestroyed;

        }

        private void OnDestroy()
        {
            _healthModel.OnHealthChanged -= HandleHealthChanged;
            _healthModel.OnDied -= HandleDestroyed;
        }

        [Inject]
        public void Construct(EffectFactory effectFactory, CastleConfig config)
        {
            _effectFactory = effectFactory;
            _config = config;
        }

        public void TakeDamage(float damage)
        {
            if (IsDestroyed || damage <= 0f) return;

            _healthModel.TakeDamage(damage);
            _effectFactory.Play(_castleHitEffect, transform.position);
        }

        public void UpgradeHealth(float amount)
        {
            _healthModel.IncreaseMaxHealth(amount);
        }

        private void HandleHealthChanged()
        {
            OnHealthChanged?.Invoke();
        }

        private void HandleDestroyed()
        {
            OnDestroyed?.Invoke();
        }
    }
}