using System;
using Code.Entity.Movement.Behaviour;
using UnityEngine;

namespace Code.Core.Utils
{
    [Serializable]
    public class EntityEntry
    {
        public string Name;
        public GameObject Prefab;
        public BehaviourConfig BehaviourConfig;

    }
}