using System.Collections.Generic;
using Code.Core;
using Code.Entity.Enemy;
using Code.Entity.Spawner;
using Code.GameSession;
using UnityEngine;

namespace Code.Entity
{
    public class EnemyManager
    {
        private GameSessionContext _ctx;
        private EnemySpawner _spawner;
        private bool _wasInit;
        public bool Ready => _wasInit;
        private long _next = 0;

        private Dictionary<long, EnemyRoot> _enemies = new();

        public void Initialize(GameSessionContext l)
        {
            _ctx = l;
            var enemies = _ctx.Get<EnemyDBData>();
            _spawner = new EnemySpawner(enemies.GetByName);
            _wasInit = true;
        }

        public void Spawn(string type, float x, float y)
        {
            var enemy = _spawner.SpawnAt(type, x, y);
            var entry = enemy.GetComponent<EnemyRoot>();
            entry.Inititalize(_ctx);
            entry.ID = ++_next;
            _enemies[entry.ID] = entry;
        }
        
        public void Release(long id)
        {
            if (!_enemies.TryGetValue(id, out var root)) return;
            _enemies[id] = null;
            _spawner.Release(root.GO);
        }

        public void Release(GameObject enemy)
        {
            if(!enemy.TryGetComponent<EnemyRoot>(out var root)) return;
            Release(root.ID);
        }

        public void Release(EnemyRoot root)
        {
            var id = root.ID;
            Release(id);
        }
    }
}