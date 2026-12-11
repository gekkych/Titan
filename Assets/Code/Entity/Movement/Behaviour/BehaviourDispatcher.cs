using Code.GameSession;
using UnityEngine;

namespace Code.Entity.Movement.Behaviour
{
    public class BehaviourDispatcher
    {
        private readonly GameSessionContext _ctx;
        private readonly EncircleBehaviour _encircle;

        public BehaviourDispatcher(GameSessionContext ctx)
        {
            _ctx = ctx;
            _encircle = new EncircleBehaviour(ctx);
        }

        public Vector2 Force(BehaviourData data)
        {
            var maxSpeed = data.MaxSpeed;
            var maxAcc = data.MaxAcc;

            switch (data.Kind)
            {
                case BehaviourKind.Nothing:
                    return Vector2.zero;

                case BehaviourKind.Seek:
                    return MovementMath.SteeringA(data.Self, data.Velocity, data.Target, maxSpeed, maxAcc);

                case BehaviourKind.Wander:
                {
                    var max = data.A;
                    var min = data.B;
                    //#TODO test it
                    var sqrNewTargetThreshold = 0.1;
                    if ((data.Self - data.Target).sqrMagnitude <= sqrNewTargetThreshold)
                        data.Target += data.Random.InsideUnitCircle().normalized *
                                       Mathf.Sqrt(data.Random.RangeFloat(min * min, max * max));
                    return MovementMath.SteeringA(data.Self, data.Velocity, data.Target, maxSpeed, maxAcc);
                }

                case BehaviourKind.Encircle:
                    return _encircle.Force(data);

                default:
                    return Vector2.zero;
            }
        }
    }
}