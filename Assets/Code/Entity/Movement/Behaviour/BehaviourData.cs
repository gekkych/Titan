using Code.Core.RandomService;
using UnityEngine;

namespace Code.Entity.Movement.Behaviour
{
    public class BehaviourData
    {
        public BehaviourKind Kind;
        public long ID;
        public RandomStream Random;
        public Vector2 Self;
        public Vector2 Velocity;
        public Vector2 Target;
        public float MaxSpeed, MaxAcc;
        public float A, B, C, D, E;

        public static BehaviourData Nothing => new BehaviourData { Kind = BehaviourKind.Nothing };

        public static BehaviourData FromConfig(long id, Vector2 self, Vector2 vel, Vector2 target, RandomStream randomStream, BehaviourConfig config)
        {
            return new BehaviourData
            {
                Kind = config.kind,
                ID = id,
                Random = randomStream,
                Self = self,
                Velocity = vel,
                Target = target,
                MaxSpeed = config.maxVelocity,
                MaxAcc = config.maxAcceleration,
                A = config.A,
                B = config.B,
                C = config.C,
                D = config.D,
                E = config.E
            };
        }

        public static BehaviourData Seek(Vector2 self, Vector2 vel, Vector2 target, float maxSpeed, float maxAcc)
        {
            return new BehaviourData
            {
                Kind = BehaviourKind.Seek,
                Self = self,
                Velocity = vel,
                Target = target,
                MaxSpeed = maxSpeed,
                MaxAcc = maxAcc
            };
        }

        public static BehaviourData Wander(RandomStream random, Vector2 self, Vector2 vel, float maxSpeed, float maxAcc, float radius, float minRadius)
        {
            return new BehaviourData
            {
                Kind = BehaviourKind.Wander,
                Random = random,
                Self = self,
                Velocity = vel,
                Target = self,
                MaxSpeed = maxSpeed,
                MaxAcc = maxAcc,
                A = radius,
                B = minRadius
            };
        }
    }
}