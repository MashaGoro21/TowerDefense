using Config;
using Towers;
using UnityEngine;
using Zenject;

namespace Factories
{
    public class TowerFactory : MonoBehaviour
    {
        private DiContainer _container;

        [Inject]
        public void Construct(DiContainer container)
        {
            _container = container;
        }

        public TowerAttack Create(TowerConfig config, Vector3 position)
        {
            return _container.InstantiatePrefabForComponent<TowerAttack>(
                config.Prefab,
                position,
                Quaternion.identity,
                null,
                new object[] { config });
        }
    }
}