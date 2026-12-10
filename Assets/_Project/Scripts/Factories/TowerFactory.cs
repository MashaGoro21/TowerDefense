using Config;
using Enemies;
using Towers;
using UnityEngine;

namespace Factories
{
    public class TowerFactory : MonoBehaviour
    {
        [SerializeField] private EnemyRegistry _enemyRegistry;
        [SerializeField] private EffectFactory _effectFactory;

        public TowerAttack Create(TowerConfig config, Vector3 position)
        {
            GameObject tower = Instantiate(config.Prefab, position, Quaternion.identity);
            TowerAttack towerAttack = tower.GetComponent<TowerAttack>();
            towerAttack.Initialize(config, _enemyRegistry, _effectFactory);

            return towerAttack;
        }
    }
}