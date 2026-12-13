using System;
using Code.Entity.Enemy;
using Code.Entity.Enemy.Health;
using Code.Entity.Movement;
using Code.Entity.Movement.Behaviour;
using Code.GameSession;
using Code.GameSession.Events.Enemy;
using UnityEngine;

namespace Code.Entity.Spawner
{
    public class EnemySpawner
    {
        private GameSessionContext _ctx;
        private EventBus _bus;
        
        private Func<string, BehaviourConfig> _behaviour;
        private Func<string, float> _maxHealth;
        private readonly EntityPool _pool;
        public int FreeCount => _pool.Count;

        public EnemySpawner(
            GameSessionContext ctx,
            Func<string, GameObject> prefabs,
            Func<string, BehaviourConfig> behaviour,
            Func<string, float> maxHealth)
        {
            _ctx = ctx;
            _bus = _ctx.Get<EventBus>();
            
            _pool = new EntityPool(prefabs);
            _behaviour = behaviour;
            _maxHealth = maxHealth;
        }

        private GameObject Spawn(string type, BehaviourConfig data = null)
        {
            var enemy = _pool.Get(type);
            var root = enemy.GetComponent<EnemyRoot>();
            root.Controller.SetBehaviour(data ?? _behaviour(type));
            root.Health.SetMaxHealth(_maxHealth(type));
            return enemy;
        }

        public GameObject SpawnAt(string type, float x, float y, float z = 0, BehaviourConfig data = null)
        {
            var go = Spawn(type);
            go.transform.position = new Vector3(x, y, z);
            return go;
        }

        public void Release(GameObject go)
        {
            _pool.Release(go);
        }
    }
}
