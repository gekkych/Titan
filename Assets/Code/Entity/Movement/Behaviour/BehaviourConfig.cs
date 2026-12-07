using Code.Entity.Targets;
using UnityEngine;

namespace Code.Entity.Movement.Behaviour
{
    [CreateAssetMenu(menuName = "Enemy/Behaviour")]

public class BehaviourConfig : ScriptableObject
    {
        [SerializeField] public BehaviourKind kind;
        [SerializeField] public Target type;
        [SerializeField] public float maxVelocity;
        [SerializeField] public float maxAcceleration;

        [Header("KIND SPECIFICS VARIABLE")] [SerializeField]
        public float A;

        [Header("KIND SPECIFICS VARIABLE")] [SerializeField] 
        public float B;

    }
}