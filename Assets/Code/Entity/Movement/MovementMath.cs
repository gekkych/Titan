using System;
using UnityEngine;

/* MY OWN CONVENTION
 *
 * ENDING WITH 'V' MEANS METHOD RETURNS VELOCITY
 * ENDING WITH 'A' MEANS METHOD RETURNS ACCELERATION
 * ENDING WITH 'P' MEANS METHOD RETURNS POSITION
 * ENDING WITH 'F' MEANS METHOD RETURNS FORCE
 *
 * I HAVE TRIED TYPED WRAPPER BUT IT'S TOO MANY CONSTRUCTORS OR
 * IMPLICIT OPERATOR THAT CAN MAKE VELOCITY->VECTOR2->POSITION THAT QUIETLY BREAKS IDEA
 */

namespace Code.Entity.Movement
{
    public static class MovementMath
    {
        public static Vector2 DesiredVelocityV(
            Vector2 pos,
            Vector2 target,
            float maxSpeed
            )
        {
            return Vector2.Normalize(target - pos) * maxSpeed;
        }

        public static Vector2 StraightTargetV(
            Vector2 pos,
            Vector2 target,
            float maxSpeed
            )
        {
            return DesiredVelocityV(pos, target, maxSpeed);
        }

        public static Vector2 SteeringA(            
            Vector2 pos,
            Vector2 vel,
            Vector2 target,
            float maxSpeed,
            float maxAcc
            )
        {
            var desired = DesiredVelocityV(pos, target, maxSpeed);
            return Vector2.ClampMagnitude(desired - vel, maxAcc);
        }
        
        public static Vector2 ArriveA(
            Vector2 pos,
            Vector2 vel,
            Vector2 target,
            float maxSpeed,
            float maxAcc,
            float slowRadius
        )
        {
            var to = target - pos;
            float dist = to.magnitude;
            if (dist < 1e-4f) return Vector2.ClampMagnitude(-vel, maxAcc);
            float speed = dist < slowRadius ? maxSpeed * dist / slowRadius : maxSpeed;
            return Vector2.ClampMagnitude(to / dist * speed - vel, maxAcc);
        }
    }
}