using System;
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
        
        private UnityEngine.Camera cam;
        
        private InputAction _leftButton;
        private InputAction _mousePos;
        private InputAction _exit;
        
        private bool _wasInit;
        private bool _drawing;

        private List<Vector2> _points = new();
        private float _nextPointTimer = 0f;
        private readonly float _updateTime = 0.05f;
        private Texture2D _debugTex;
        
        public void Initialize(GameSessionContext l)
        {
            cam = UnityEngine.Camera.main;
            
            _ctx = l;
            _input = _ctx.Get<InputModeController>();
            
            _mousePos = _input.DrawingControls.FindAction("MousePos");
            
            _leftButton = _input.DrawingControls.FindAction("StartedDraw");
            _leftButton.started += LeftButtonOnStart;
            _leftButton.canceled += LeftButtonOnEnd;
            _input.GameplayControls.FindAction("Draw").performed += _ => _input.SetInputMode(InputModes.Drawing);
            
            _exit = _input.DrawingControls.FindAction("Exit");
            _exit.performed += _ => _input.SetInputMode(InputModes.Gameplay);
            InitTex();
            
            _wasInit = true;
        }

        private void InitTex()
        {
            _debugTex = new Texture2D(8, 8);
            var color = Color.blueViolet;
            var pixels = new Color[8 * 8];
            for (int i = 0; i < pixels.Length; ++i)
            {
                pixels[i] = color;
            }
            _debugTex.SetPixels(pixels);
            _debugTex.Apply();
        }

        private void LeftButtonOnStart(InputAction.CallbackContext obj)
        {
            _nextPointTimer = 0f;
            _points.Clear();
            _drawing = true;
        }

        private void LeftButtonOnEnd(InputAction.CallbackContext obj)
        {
            _nextPointTimer = 0f;
            _points.Clear();
            _drawing = false;
        }

        private void Update()
        {
            if (!_wasInit) return;
            if (!_drawing) return;

            _nextPointTimer += Time.deltaTime;
            if (_nextPointTimer >= _updateTime)
            {
                _points.Add(_mousePos.ReadValue<Vector2>());
                _nextPointTimer = 0f;
            }
        }

        private void OnGUI()
        {
            if(!_drawing) return;

            foreach (var p in _points)
            {
                GUI.DrawTexture(new Rect(new Vector2(p.x, Screen.height-p.y), new Vector2(8, 8)), _debugTex);
            }
        }

        private Vector3 ScreenToWorld(Vector2 screen)
        {
            var z = -cam.transform.position.z;
            var w = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, z));
            w.z = 0f;
            return w;
        }
    }
}