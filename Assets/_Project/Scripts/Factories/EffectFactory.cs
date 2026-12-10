using System.Collections;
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
        private WaitForSeconds _effectLifetimeWait;

        private void Awake()
        {
            _effectLifetimeWait = new WaitForSeconds(_effectLifeTime);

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

        private IEnumerator ReleaseAfterDelay(GameObject effect, ObjectPool<GameObject> pool, float lifetime)
        {
            yield return _effectLifetimeWait;

            pool.Release(effect);
        }

        private void OnDestroy()
        {
            StopAllCoroutines();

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

            StartCoroutine(ReleaseAfterDelay(effect, pool, _effectLifeTime));
        }
    }
}