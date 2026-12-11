using System;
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

        private BehaviourDispatcher _dispatcher;
        
        [SerializeField] private float MaxVelocity = 5f;
        
        public long ID              { get;         set; }
        public Vector2 Position     { get; private set; }
        public Vector2 Velocity     { get; private set; }
        public Vector2 Acceleration { get; private set; }
        public Vector2 Target       { get; private set; }

        private BehaviourConfig Behaviour { get; set; }

        public void SetBehaviour(BehaviourConfig data) => Behaviour = data;

        private void Awake()
        {
            Position   = transform.position;
            Velocity     = Vector2.zero;
            Acceleration = Vector2.zero;
            Target       = Vector2.zero;
        }

        private void OnEnable()
        {
            Position = transform.position;
            Velocity = Vector2.zero;
            Target = Position;
        }

        public void Initialize(GameSessionContext ctx)
        {
            _ctx = ctx;
            _targetProvider = _ctx.Get<TargetProvider>();
            _randomProvider = _ctx.Get<RandomProvider>();
            _dispatcher = new BehaviourDispatcher(_ctx);
            _wasInit = true;
        }

        public void Nudge(Vector2 delta) => Position += delta;
        
        private void FixedUpdate()
        {
            if (!_wasInit) return;
            var target = _targetProvider.GetByType(Behaviour?.type ?? Targets.Target.NULL);
            Vector2 pos;
           
            if (target)
            {
                pos = target.position;
            }
            else
            {
                pos = Position;
            }

            BehaviourData data;
            if (Behaviour)
            {
                data = BehaviourData.FromConfig(
                    ID,
                    transform.position,
                    Velocity,
                    pos,
                    _randomProvider.Current,
                    Behaviour);
            }
            else
            {
                data = BehaviourData.Nothing;
            }
            
            var steeringForce = _dispatcher.Force(data);
            Target = data.Target;
            
            Velocity += steeringForce / (Behaviour?.reactionTime ?? 1) * Time.deltaTime;
            Position += Velocity * Time.deltaTime;
            transform.position = Position;
        }
    }
}