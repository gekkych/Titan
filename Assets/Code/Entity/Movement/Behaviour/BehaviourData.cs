using UnityEngine;

namespace Code.Entity.Movement.Behaviour
{
    public class BehaviourData
    {
        public BehaviourKind Kind;
        public Vector2 Self;
        public Vector2 Velocity;
        public Vector2 Target;
        public float A, B, C, D;

        public static BehaviourData Nothing => new BehaviourData { Kind = BehaviourKind.Nothing };
        
        public static BehaviourData Seek(Vector2 self, Vector2 vel, Vector2 target, float maxSpeed, float maxAcc)
        {
            return new BehaviourData
            {
                Kind = BehaviourKind.Seek, 
                Self = self,
                Velocity = vel,
                Target = target,
                A = maxSpeed,
                B = maxAcc
            };
        }
        
        public static BehaviourData Wander(Vector2 self, Vector2 vel, float maxSpeed, float maxAcc, float radius)
        {
            return new BehaviourData
            {
                Kind = BehaviourKind.Wander, 
                Self = self,
                Velocity = vel,
                Target = self,
                A = maxSpeed,
                B = maxAcc,
                C = radius
            };
        }
        
    }
}