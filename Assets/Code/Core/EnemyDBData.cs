using System.Collections.Generic;
using Code.Entity.Enemy;
using UnityEngine;

namespace Code.Core
{
    public class EnemyDBData : MonoBehaviour
    {
        public EnemyPrefabs DB { get; private set; }
        private readonly Dictionary<string, GameObject> _byType = new();

        public void Init(EnemyPrefabs ep)
        {
            DB = ep;
            foreach (var entry in DB.Prefabs)
            {
                _byType.Add(entry.Name, entry.Prefab);
            }
        }

        public GameObject GetByName(string pName)
        {
            return _byType.GetValueOrDefault(pName);
        }

        public bool TryGetByName(string pName, out GameObject prefab)
        {
            if (_byType.TryGetValue(pName, out var p))
            {
                prefab = p;
                return true;
            }

            prefab = null;
            return false;
        }
    }
}