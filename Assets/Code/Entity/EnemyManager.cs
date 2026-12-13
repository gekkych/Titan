using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Entity.Enemy;
using Code.Entity.Spawner;
using Code.GameSession;
using Code.GameSession.Events.Enemy;
using UnityEngine;

namespace Code.Entity
{
    public class EnemyManager
    {
        private GameSessionContext _ctx;
        private EventBus _bus;
        private Action<EnemyDiedEvent> onDeath;
        
        private EnemySpawner _spawner;
        private bool _wasInit;
        public bool Ready => _wasInit;
        private long _next = 0;

        private Dictionary<long, EnemyRoot> _enemies = new();

        public IEnumerable<EnemyRoot> All
        {
            get { return _enemies.Values.Where(e => e != null && e.Ready); }
        }
        public int InUseCount => All.Count();
        public int NotUseCount => _spawner.FreeCount;

        public void Initialize(GameSessionContext l)
        {
            _ctx = l;
            var provider = _ctx.Get<DBProvider>();
            _bus = _ctx.Get<EventBus>();
            _spawner = new EnemySpawner(
                ctx: _ctx,
                prefabs: provider.GetEnemyByName,
                behaviour: provider.GetBehaviourByName,
                maxHealth: provider.GetMaxHealthByType);
            _wasInit = true;

            onDeath = e => Release(e.ID);
            _bus.Subscribe(onDeath); 
        }

        public void Spawn(string type, float x, float y)
        {
            var enemy = _spawner.SpawnAt(type, x, y);
            var entry = enemy.GetComponent<EnemyRoot>();
            entry.Inititalize(_ctx);
            entry.ID = ++_next;
            _enemies[entry.ID] = entry;
            enemy.SetActive(true);
        }
        
        public void Release(long id)
        {
            if (!_enemies.Remove(id, out var root)) return;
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

        public void GetNear(Vector2 center, float radius, List<EnemyRoot> resultBuffer)
        {
            resultBuffer.Clear();
            var rSqr = radius * radius;
            resultBuffer.AddRange(_enemies.Values.Where(e => e.Ready && (e.Controller.Position - center).sqrMagnitude <= rSqr));
        }
        
    }
}