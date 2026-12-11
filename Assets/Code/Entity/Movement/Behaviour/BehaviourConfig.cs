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
        [SerializeField] public float reactionTime;

        [Header("KIND SPECIFICS VARIABLE")]
        [SerializeField] public float A;
        [SerializeField] public float B;
        [SerializeField] public float C;
        [SerializeField] public float D;
        [SerializeField] public float E;
    }
}