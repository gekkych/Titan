using System;
using Code.Entity.Movement;
using Code.Entity.Movement.Behaviour;
using UnityEngine;

namespace Code.Entity.Spawner
{
    public class EnemySpawner
    {
        //public Service API
        //SPAWN ENTITY AT;
        //SPAWN BUNCH;
        //SPAWN IN CIRCLE;
        //EVERY ABOVE BUT COROUTINE
        //GET ENTITY ALMOST ACTIVATED (NO COORDS, SET_ACTIVE = FALSE)
        //SPAWN HISTORY
        //DON'T KNOW IF IT SHOULD MAKE EVENT FOR EVERY SPAWN
        //OR IF FOR EXAMPLE ON BUNCH JUST EVENT BUNCH_SPAWNED
        
        //FOR EXAMPLE SPAWNED ENEMY LATE TAKE FOR ITSELF ENEMY_MANAGER
        //I THINK MAKE SEVERAL SPAWNER FOR PROJECTILES, ENEMIES. IDK FOR RIGHT NOW
        //WHAT BIG DIFFERENCE BETWEEN THEM IN SPAWNING TERMS. THOUGH:/
        
        //#TODO I WANT TO SEE FREAKING MOVING CREEP SO I'm to be faster in implementation solo enemy spawn and behaviour injection
        //I DON'T REALLY LIKE HOW MANY TASK I HAVE TO SEE JUST ONE NEUTRAL CREEP
        //HOPE IT WILL BE PAYING ITSELF OFF
        private Func<string, BehaviourConfig> _behaviour;
        private readonly EntityPool _pool;
        public int FreeCount => _pool.Count;
        
        public EnemySpawner(Func<string, GameObject> prefabs, Func<string, BehaviourConfig> behaviour)
        {
            _pool = new EntityPool(prefabs);
            _behaviour = behaviour;
        }

        private GameObject Spawn(string type, BehaviourConfig data = null)
        {
            var enemy = _pool.Get(type);
            enemy.GetComponent<MovementController>().SetBehaviour(data ?? _behaviour(type));
            return enemy;
        }

        public GameObject SpawnAt(string type, float x, float y, float z = 0, BehaviourConfig data = null)
        {
            var go = Spawn(type);
            go.transform.position = new Vector3(x, y, z);
            return go;
        }

        public void Release(GameObject go)
        {
            _pool.Release(go);
        }
    }
}