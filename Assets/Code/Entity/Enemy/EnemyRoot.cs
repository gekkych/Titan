using Code.Entity.Enemy.Health;
using Code.Entity.Movement;
using Code.GameSession;
using Code.GameSession.Events.Enemy;
using UnityEngine;

namespace Code.Entity.Enemy
{
    public class EnemyRoot : MonoBehaviour
    {
        public long ID { get; set; }
        public GameObject GO => gameObject;
        
        public MovementController Controller { get; private set; }
        public HealthComponent<EnemyDiedEvent> Health { get; private set; }

        private GameSessionContext _ctx;
        private EventBus _bus;
        public bool Ready;

        public void Inititalize(GameSessionContext ctx)
        {
            _ctx = ctx;
            
            Controller = GetComponent<MovementController>();
            Controller.Initialize(_ctx);
            Controller.ID = ID;

            Health = new HealthComponent<EnemyDiedEvent>() {RootID = ID};
            Health.Initialize(_ctx.Get<EventBus>());
            Health.SetDiedEvent(() => new EnemyDiedEvent(ID));
            
            Ready = true;
        }
    }
}