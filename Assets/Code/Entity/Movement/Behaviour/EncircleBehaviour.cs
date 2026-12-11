using Code.Entity.Targets;
using Code.GameSession;
using UnityEngine;

namespace Code.Entity.Movement.Behaviour
{
    public class EncircleBehaviour
    {
        private const float BlendWidth = 1.5f;
        private const float ArriveSlowRadius = 0.6f;
        private const float MinMoveSpeed = 0.2f; 
        private const float FullMoveSpeed = 1.5f; 

        private readonly GameSessionContext _ctx;
        private TargetProvider _targets;
        private Transform _cachedPlayer;
        private Rigidbody2D _playerBody;

        public EncircleBehaviour(GameSessionContext ctx) => _ctx = ctx;

        public Vector2 Force(BehaviourData d)
        {
            var player = d.Target;
            float dist = (player - d.Self).magnitude;
            if (dist < 1e-4f) return Vector2.zero;

            float ringR = Mathf.Max(0.1f, d.A);
            float farDist = Mathf.Max(ringR + 0.1f, d.B);
            float depth = Mathf.Clamp01(d.C);
            float gapHalf = Mathf.Clamp(d.D, 0f, 170f) * Mathf.Deg2Rad;
            
            
            int seed = d.Random != null ? d.Random.Seed : 0;
            float hAngle = Hash01(d.ID, seed, 1);
            float hRadius = Hash01(d.ID, seed, 2);

            float myRadius = ringR * (1f - depth * hRadius); // band, so enemies don't form a thin line
            float slotAngle = hAngle * Mathf.PI * 2f - Mathf.PI;


            var fwd = PlayerForward(out float moveFactor);
            float g = gapHalf * moveFactor;
            if (g > 1e-3f)
            {
                float fAngle = Mathf.Atan2(fwd.y, fwd.x);
                float rel = WrapPi(slotAngle - fAngle);
                float sign = rel >= 0f ? 1f : -1f;

                rel = sign * (g + Mathf.Abs(rel) / Mathf.PI * (Mathf.PI - g));
                slotAngle = fAngle + rel;
            }

            var slotPoint = player + new Vector2(Mathf.Cos(slotAngle), Mathf.Sin(slotAngle)) * myRadius;
            d.Target = slotPoint; 


            var fromPlayer = d.Self - player;
            float phi = Mathf.Atan2(fromPlayer.y, fromPlayer.x);
            float delta = WrapPi(slotAngle - phi);
            float side = delta >= 0f ? 1f : -1f;
            var tangent = side * new Vector2(-Mathf.Sin(phi), Mathf.Cos(phi));


            float k = Mathf.Clamp01(Mathf.InverseLerp(myRadius, farDist, dist));
            float angW = Mathf.Clamp01(Mathf.Abs(delta) / 0.5f);
            var seek = MovementMath.SteeringA(d.Self, d.Velocity, player, d.MaxSpeed, d.MaxAcc);
            var farAcc = Vector2.ClampMagnitude(seek + tangent * (d.MaxAcc * d.E * k * angW), d.MaxAcc);
            
            var nearAcc = MovementMath.ArriveA(d.Self, d.Velocity, slotPoint, d.MaxSpeed, d.MaxAcc, ArriveSlowRadius);

            float w = 1f - Mathf.Clamp01((dist - myRadius) / BlendWidth);
            return Vector2.Lerp(farAcc, nearAcc, w);
        }

        private Vector2 PlayerForward(out float factor)
        {
            factor = 0f;
            _targets ??= _ctx.Get<TargetProvider>();
            var p = _targets.Player;
            if (!p) return Vector2.zero;

            if (p != _cachedPlayer)
            {
                _cachedPlayer = p;
                _playerBody = p.GetComponent<Rigidbody2D>();
            }

            if (!_playerBody) return Vector2.zero;

            var v = _playerBody.linearVelocity;
            float s = v.magnitude;
            if (s < MinMoveSpeed) return Vector2.zero;

            factor = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(MinMoveSpeed, FullMoveSpeed, s));
            return v / s;
        }

        private static float WrapPi(float a)
        {
            while (a > Mathf.PI) a -= Mathf.PI * 2f;
            while (a <= -Mathf.PI) a += Mathf.PI * 2f;
            return a;
        }
        
        private static float Hash01(long id, int seed, uint salt)
        {
            ulong x = (ulong)id * 0x9E3779B97F4A7C15UL
                      + (ulong)(uint)seed * 0xD6E8FEB86659FD93UL
                      + salt * 0xBF58476D1CE4E5B9UL;
            x ^= x >> 30; x *= 0xBF58476D1CE4E5B9UL;
            x ^= x >> 27; x *= 0x94D049BB133111EBUL;
            x ^= x >> 31;
            return (x >> 40) * (1f / (1 << 24));
        }
    }
}