using Code.Core.RandomService;
using Code.Entity.Movement.Behaviour;
using Code.Entity.Targets;
using Code.GameSession;
using UnityEngine;

namespace Code.Entity.Movement
{
    public class MovementController : MonoBehaviour
    {
        private GameSessionContext _ctx;
        private bool _wasInit;

        private TargetProvider _targetProvider;
        private RandomProvider _randomProvider;
        
        [SerializeField] private float MaxVelocity = 5f;
        
        public Vector2 Position     { get; private set; }
        public Vector2 Velocity     { get; private set; }
        public Vector2 Acceleration { get; private set; }

        private BehaviourConfig Behaviour { get; set; }

        public void SetBehaviour(BehaviourConfig data) => Behaviour = data;

        private void Awake()
        {
            Position   = transform.position;
            Velocity     = Vector2.zero;
            Acceleration = Vector2.zero;
        }

        public void Initialize(GameSessionContext ctx)
        {
            _ctx = ctx;
            _targetProvider = _ctx.Get<TargetProvider>();
            _randomProvider = _ctx.Get<RandomProvider>();
            _wasInit = true;
        }

        private void FixedUpdate()
        {
            if (!_wasInit) return;
            var steeringForce = !Behaviour ? 
                BehaviourDispatcher.Force(BehaviourData.Nothing) : 
                BehaviourDispatcher.Force(BehaviourData.FromConfig(
                    transform.position,
                    Velocity,
                    _targetProvider.GetByType(Behaviour.type).position,
                    _randomProvider.Current,
                    Behaviour));
            Velocity += steeringForce * Time.deltaTime;
            Position += Velocity * Time.deltaTime;
            transform.position = Position;
        }
    }
}