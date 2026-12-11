using System.Collections.Generic;
using Code.Core; 
using Code.Core.Controls;
using Code.GameSession;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Battle.DrawSystem
{
    public class DrawInputController : MonoBehaviour, ILocatorInit<GameSessionContext>
    {
        private GameSessionContext _ctx;
        private InputModeController _input;
        private DrawingSystem _draw;
        
        private InputAction _leftButton;
        private InputAction _mousePos;
        private InputAction _exit;
        
        private bool _wasInit;

        private List<Vector2> _points = new();
        private float _nextPointTimer = 0f;
        private readonly float _updateTime = 0.05f;
        
        public void Initialize(GameSessionContext l)
        {
            
            _ctx = l;
            _input = _ctx.Get<InputModeController>();
            _draw = _ctx.Get<DrawingSystem>();
            
            _mousePos = _input.DrawingControls.FindAction("MousePos");
            
            _leftButton = _input.DrawingControls.FindAction("StartedDraw");
            _leftButton.started += LeftButtonOnStart;
            _leftButton.canceled += LeftButtonOnEnd;
            _input.GameplayControls.FindAction("Draw").performed += _ => _input.SetInputMode(InputModes.Drawing);
            
            _exit = _input.DrawingControls.FindAction("Exit");
            _exit.performed += _ => _input.SetInputMode(InputModes.Gameplay);
            _wasInit = true;
        }


        private void LeftButtonOnStart(InputAction.CallbackContext obj)
        {
            _nextPointTimer = 0f;
            if (!_draw.Drawing) _draw.StartStroke();
        }

        private void LeftButtonOnEnd(InputAction.CallbackContext obj)
        {
            _nextPointTimer = 0f;
            if (_draw.Drawing) _draw.EndStroke();
        }

        private void Update()
        {
            if (!_wasInit) return;
            if (!_draw.Drawing) return;

            _nextPointTimer += Time.deltaTime;
            if (_nextPointTimer >= _updateTime)
            {
                _draw.AddPoint(_mousePos.ReadValue<Vector2>());
                _nextPointTimer = 0f;
            }
        }
    }
}