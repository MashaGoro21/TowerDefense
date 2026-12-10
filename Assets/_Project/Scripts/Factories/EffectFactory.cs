using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Factories
{
    public class EffectFactory : MonoBehaviour
    {
        [SerializeField] private int _defaultCapacity = 10;
        [SerializeField] private int _maxPoolSize = 50;

        private Dictionary<GameObject, ObjectPool<GameObject>> _pools;

        private void Awake()
        {
            _pools = new Dictionary<GameObject, ObjectPool<GameObject>>();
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
                _defaultCapacity,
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
            yield return new WaitForSeconds(lifetime);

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

        public void Play(GameObject prefab, Vector3 position, Quaternion rotation, float lifetime)
        {
            if (prefab == null) return;

            ObjectPool<GameObject> pool = GetPool(prefab);
            GameObject effect = pool.Get();

            effect.transform.SetPositionAndRotation(position, rotation);
            effect.SetActive(true);

            StartCoroutine(ReleaseAfterDelay(effect, pool, lifetime));
        }
    }
}