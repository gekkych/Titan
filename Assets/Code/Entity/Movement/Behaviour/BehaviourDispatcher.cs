using UnityEngine;

namespace Code.Entity.Movement.Behaviour
{
    public static class BehaviourDispatcher
    {
        public static Vector2 Force(BehaviourData data)
        {
            //COUNT IT AS CONVENTION
            var maxSpeed = data.MaxSpeed;
            var maxAcc = data.MaxAcc;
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
            //NO TARGET WANDER BRANCH
            if (data.Kind == BehaviourKind.Wander)
            {
                var radius = data.A;
                //#TODO test it 
                var sqrNewTargetThreshold = 0.1 * radius;
                //if we close enough to target then we find new target in radius
                //#ARCHIVE_TODO make RandomService and inject its value by seed
                //#DONE
                if ((data.Self - data.Target).sqrMagnitude <= sqrNewTargetThreshold) 
                    data.Target += data.Random.InsideUnitCircle() * radius;
                return MovementMath.SteeringA(data.Self, data.Velocity, data.Target, maxSpeed, maxAcc);
            }

            return Vector2.zero;
        }
    }
}