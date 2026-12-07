using System;
using Code.Core.Controls;
using Code.Core.FSM;
using Code.Core.RandomService;
using Code.Entity.Enemy;
using Code.Entity.Movement.Behaviour;
using Code.Player;
using DebugUtils;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Code.Core
{
    public class BootLoader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset action;
        [SerializeField] private PlayerDB playerDB;
        [SerializeField] private EnemyPrefabs enemyDB;
        [SerializeField] private StandardBehaviourDB behaviourDB;
        
        private Service _service;
        private GameFSM _gameFsm;
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            Bootstrap();
        }

        private void Bootstrap()
        {
            _service = new Service();
            CreateSubsystem<InputModeController>("InputModeController", 
                l => l.Initialize(action));

            CreateSubsystem<RandomProvider>("Random",
                data => data.Initialize());
            
            CreateSubsystem<PlayerDBData>("PlayerDB", 
                data => data.Init(playerDB));

            CreateSubsystem<EnemyDBData>("EnemyDB",
                data => data.Init(enemyDB));
            
            var fsm = CreateSubsystem<GameFSM>("FSM");
            
            CreateSubsystem<DebugMenu>("DebugMenu",
                l => l.Initialize(_service));
            
            CreateSubsystem<SceneLoader>("SceneLoader");
            
            fsm.Initialize(new MainMenuState(_service));
        }
        
        private T CreateSubsystem<T>(string objectName, Action<T> init = null, bool register = true) where T: Component
        {
            var obj = new GameObject(objectName);
            obj.transform.SetParent(transform);
            
            var component = obj.AddComponent<T>();
            init?.Invoke(component);
            if (register) _service.Register(component);
            return component;
        } 
    }
}