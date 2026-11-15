using System;
using Code.Core.Controls.FSM;
using Code.Player;
using Debug;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Code.Core
{
    public class BootLoader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset action;
        [SerializeField] private PlayerDB playerDB;
        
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

            CreateSubsystem<PlayerDBData>("PlayerDB", 
                data => data.Init(playerDB));
            
            var fsm = CreateSubsystem<GameFSM>("FSM");
            
            CreateSubsystem<DebugMenu>("DebugMenu",
                l => l.Initialize(_service));
            
            CreateSubsystem<SceneLoader>("SceneLoader");
            
            fsm.Initialize(new MainMenuState(_service));
        }
        
        private T CreateSubsystem<T>(string objectName, Action<T> init = null, bool register = true) where T : Component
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