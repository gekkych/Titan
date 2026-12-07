using System.Collections.Generic;
using UnityEngine;

namespace Code.Entity.Movement.Behaviour
{
    [CreateAssetMenu(menuName = "Enemy/BehaviourDB")]
    public class StandardBehaviourDB : ScriptableObject
    {
        [SerializeField] public List<StandardBehaviourEntry> DB;
    }
}