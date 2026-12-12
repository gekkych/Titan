using System.Collections.Generic;
using Code.Core.Utils;
using Code.Entity.Enemy;
using Code.Entity.Movement.Behaviour;
using Code.Player;
using UnityEngine;

namespace Code.Core
{
    public class DBProvider : MonoBehaviour
    {
        public PlayerDB Players { get; private set; }
        public EnemyPrefabs Enemies { get; private set; }
        public StandardBehaviourDB Behaviours { get; private set; }
        
        private readonly Dictionary<string, EntityEntry> _enemyByType = new();
        private readonly Dictionary<string, BehaviourConfig> _behByType = new();

        public void Initialize(PlayerDB p, EnemyPrefabs e, StandardBehaviourDB b)
        {
            Players = p;
            Enemies = e;
            Behaviours = b;

            foreach (var entry1 in Enemies.Prefabs)
            {
                _enemyByType[entry1.Name] = entry1;
            }

            foreach (var entry2 in Behaviours.DB)
            {
                _behByType[entry2.name] = entry2._config;
            }
        }

        public GameObject GetEnemyByName(string type)
        {
            return _enemyByType.GetValueOrDefault(type).Prefab;
        }

        public float GetMaxHealthByType(string type)
        {
            return _enemyByType.GetValueOrDefault(type).MaxHp;
        }

        public BehaviourConfig GetBehaviourByName(string type)
        {
            return _behByType.GetValueOrDefault(type);
        }
    }
}