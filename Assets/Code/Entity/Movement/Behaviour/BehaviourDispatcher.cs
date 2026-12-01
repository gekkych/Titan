using UnityEngine;

namespace Code.Entity.Movement.Behaviour
{
    public static class BehaviourDispatcher
    {
        public static Vector2 Force(BehaviourData data)
        {
            //COUNT IT AS CONVENTION
            var maxSpeed = data.A;
            var maxAcc = data.B;
            //NOTHING BRANCH
            if (data.Kind == BehaviourKind.Nothing)
            {
                return Vector2.zero;
            }
            //SEEK BRANCH
            if (data.Kind == BehaviourKind.Seek)
            {
                return MovementMath.SteeringA(data.Self, data.Velocity, data.Target, maxSpeed, maxAcc);
            }

            if (data.Kind == BehaviourKind.Wander)
            {
                var radius = data.C;
                //#TODO test it 
                var sqrNewTargetThreshold = 0.1 * radius;
                //if we close enough to target then we find new target in radius
                //#TODO make RandomService and inject its value by seed
                if ((data.Self - data.Target).sqrMagnitude <= sqrNewTargetThreshold) 
                    data.Target += Random.insideUnitCircle * radius;
                return MovementMath.SteeringA(data.Self, data.Velocity, data.Target, maxSpeed, maxAcc);
            }

            return Vector2.zero;
        }
    }
}