using Code.Entity.Movement.Behaviour;
using UnityEngine;

namespace Code.Entity.Movement
{
    public class MovementController : MonoBehaviour
    {
        [SerializeField] private float MaxVelocity = 5f;
        
        public Vector2 Position     { get; private set; }
        public Vector2 Velocity     { get; private set; }
        public Vector2 Acceleration { get; private set; }

        private BehaviourData Data { get; set; }

        private void Awake()
        {
            Data = BehaviourData.Nothing;
            Position   = transform.position;
            Velocity     = Vector2.zero;
            Acceleration = Vector2.zero;
        }

        private void FixedUpdate()
        {
            var steeringForce = BehaviourDispatcher.Force(Data);
            Velocity += steeringForce * Time.deltaTime;
            Position += Velocity * Time.deltaTime;
            transform.position = Position;
            Data.Self = Position;
            Data.Velocity = Velocity;
        }
    }
}