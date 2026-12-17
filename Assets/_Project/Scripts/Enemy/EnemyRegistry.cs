using System.Collections.Generic;

namespace Enemies
{
    public class EnemyRegistry
    {
        public IReadOnlyList<Enemy> Enemies => _enemies;
        
        private readonly List<Enemy> _enemies = new List<Enemy>();

        public void RegisterEnemy(Enemy enemy)
        {
            if (enemy != null && !_enemies.Contains(enemy))
            {
                _enemies.Add(enemy);
            }
        }

        public void UnregisterEnemy(Enemy enemy)
        {
            _enemies.Remove(enemy);
        }
    }
}