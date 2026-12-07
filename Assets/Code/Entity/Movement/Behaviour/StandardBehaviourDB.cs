using System.Collections.Generic;
using UnityEngine;

namespace Code.Entity.Movement.Behaviour
{
    public class StandardBehaviourDB : ScriptableObject
    {
        [SerializeField] private List<StandardBehaviourEntry> DB;

        public BehaviourConfig Get(string type)
        {
            return DB.Find(entry => entry.name == type)._config;
        }
    }
}