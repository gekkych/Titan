using System.Collections.Generic;
using Code.Core;
using Code.Entity.Targets;
using Code.GameSession;
using Code.GameSession.Events.Enemy;
using UnityEngine;

namespace Code.Entity.Enemy.Physics
{
    //ONLY FOR TESTS.
    public class EnemyKiller3000 : MonoBehaviour, ILocatorInit<GameSessionContext>
    {
        private GameSessionContext _ctx;
        private EventBus _bus;
        private TargetProvider _provider;
        private EnemyManager _manager;

        private List<EnemyRoot> toRemove = new();

        [SerializeField] private float radius = 1f;
        [SerializeField] private bool on;
        
        public void Initialize(GameSessionContext l)
        {
            _ctx = l;
            _bus = _ctx.Get<EventBus>();
            _manager = _ctx.Get<EnemyManager>();
            _provider = _ctx.Get<TargetProvider>();
        }

        private void Update()
        {
            toRemove.Clear();
            if (!on) return;
            foreach (var e in _manager.All)
            {
                if (!e.Ready) continue;
                if (!e) continue;
                if ((e.transform.position - _provider.Player.position).magnitude <= radius)
                {
                    toRemove.Add(e);
                }
            }
            foreach(var e in toRemove) _bus?.Emit<EnemyDiedEvent>(new EnemyDiedEvent(e.ID));
        }
    }
}