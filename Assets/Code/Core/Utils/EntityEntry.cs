using System;
using UnityEngine;

namespace Code.Core.Utils
{
    [Serializable]
    public class EntityEntry
    {
        public string Name;
        public GameObject Prefab;
        public float MaxHp;
    }
}