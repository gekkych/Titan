using System.Collections.Generic;
using Code.Core.Utils;
using UnityEngine;

namespace Code.Entity.Enemy
{
    [CreateAssetMenu(menuName = "Enemy/DB")]
    public class EnemyPrefabs : ScriptableObject
    {
        [SerializeField] public List<EntityEntry> Prefabs;
    }

    
}