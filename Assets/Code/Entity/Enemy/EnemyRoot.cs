using Code.Entity.Enemy.Health;
using Code.Entity.Movement;
using Code.GameSession;
using UnityEngine;

namespace Code.Entity.Enemy
{
    public class EnemyRoot : MonoBehaviour
    {
        public long ID { get; set; }
        public GameObject GO => gameObject;
        
        public MovementController Controller { get; private set; }
        public HealthComponent Health { get; set; }
        
        private GameSessionContext _ctx;
        public bool Ready;

        public void Inititalize(GameSessionContext ctx)
        {
            _ctx = ctx;
            
            Controller = GetComponent<MovementController>();
            Controller.Initialize(_ctx);
            Controller.ID = ID;
            
            Ready = true;
        }
    }
}