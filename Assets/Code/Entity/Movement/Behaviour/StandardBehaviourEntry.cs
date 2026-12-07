using UnityEngine;

namespace Code.Entity.Movement.Behaviour
{
    [CreateAssetMenu(menuName = "Enemy/StandardBehaviour")]
    public class StandardBehaviourEntry : ScriptableObject
    {
        [SerializeField] public string name;
        [SerializeField] public BehaviourConfig _config;
    }
}