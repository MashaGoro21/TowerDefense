using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Factories
{
    public class EffectFactory : MonoBehaviour
    {
        [SerializeField] private GameObject[] _effectPrefabs;
        [SerializeField] private int _initialPoolSize = 10;
        [SerializeField] private int _maxPoolSize = 50;

        private Dictionary<GameObject, ObjectPool<GameObject>> _pools;
        private float _effectLifeTime = 2f;
        private CancellationTokenSource _effectReleaseCts;

        private void Awake()
        {
            _effectReleaseCts = new CancellationTokenSource();

            _pools = new Dictionary<GameObject, ObjectPool<GameObject>>();

            foreach(GameObject prefab in _effectPrefabs)
            {
                if (prefab == null || _pools.ContainsKey(prefab)) continue;

                ObjectPool<GameObject> pool = GetPool(prefab);
                PrewarmPool(pool);
            }
        }

        private ObjectPool<GameObject> GetPool(GameObject prefab)
        {
            if (_pools.TryGetValue(prefab, out var pool))
                return pool;

            pool = new ObjectPool<GameObject>(
                () => CreateEffect(prefab),
                null,
                OnReleaseEffect,
                OnDestroyEffect,
                true,
                _initialPoolSize,
                _maxPoolSize
            );

            _pools.Add(prefab, pool);

            return pool;
        }

        private GameObject CreateEffect(GameObject prefab)
        {
            GameObject effect = Instantiate(prefab, transform);
            effect.SetActive(false);

            return effect;
        }

        private void OnReleaseEffect(GameObject effect)
        {
            effect.SetActive(false);
        }

        private void OnDestroyEffect(GameObject effect)
        {
            Destroy(effect);
        }

        private async UniTask ReleaseAfterDelayAsync(
            GameObject effect, 
            ObjectPool<GameObject> pool,
            CancellationToken cancellationToken)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(_effectLifeTime), cancellationToken: cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();
            pool.Release(effect);
        }

        private void CancelEffectRelease()
        {
            _effectReleaseCts?.Cancel();
            _effectReleaseCts?.Dispose();
            _effectReleaseCts = null;
        }

        private void OnDestroy()
        {
            CancelEffectRelease();

            if (_pools == null) return;

            foreach (var pool in _pools.Values)
            {
                pool.Dispose();
            }

            _pools.Clear();
        }

        private void PrewarmPool(ObjectPool<GameObject> pool)
        {
            List<GameObject> effects = new List<GameObject>(_initialPoolSize);

            for(int i = 0; i < _initialPoolSize; i++)
            {
                effects.Add(pool.Get());
            }

            foreach(GameObject effect in effects)
            {
                pool.Release(effect);
            }
        }

        public void Play(GameObject prefab, Vector3 position)
        {
            if (prefab == null) return;

            ObjectPool<GameObject> pool = GetPool(prefab);
            GameObject effect = pool.Get();

            effect.transform.SetPositionAndRotation(position, Quaternion.identity);
            effect.SetActive(true);

            ReleaseAfterDelayAsync(effect, pool, _effectReleaseCts.Token).Forget();
        }
    }
}