using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Core.Controls
{
    public class InputModeController : MonoBehaviour
    {

        [SerializeField] private InputActionAsset action;
        public InputActionMap SystemControls { get; private set; }
        public InputActionMap GameplayControls { get; private set; }
        public InputActionMap DebugControls { get; private set; }
        public InputActionMap DrawingControls { get; private set; }
    
        public InputActionMap Current { get; private set; }
        public InputModes CurrentMode { get; private set; }

        public void Initialize(InputActionAsset input)
        {
            action = input;
            GameplayControls = action.FindActionMap("Gameplay");
            DebugControls = action.FindActionMap("Debug");
            SystemControls = action.FindActionMap("System");
            DrawingControls = action.FindActionMap("Drawing");
        
            SystemControls.Enable(); //always on
            GameplayControls.Enable();
            Current = GameplayControls;
            CurrentMode = InputModes.Gameplay;
            DebugControls.Disable();
            DrawingControls.Disable();
        
            SystemControls.FindAction("ToggleDebug").performed += ToggleDebug;
        }

        private void OnDestroy()
        {
            if (SystemControls == null) return;
            SystemControls.FindAction("ToggleDebug").performed -= ToggleDebug;
        }

        public void SetInputMode(InputModes mode)
        {
            if (mode == CurrentMode) return;
            var toEnable = mode switch
            {
                InputModes.Gameplay => GameplayControls,
                InputModes.Debug => DebugControls,
                InputModes.Drawing => DrawingControls,
                _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null)
            };
            Current.Disable();
            Current = toEnable;
            CurrentMode = mode;
            Current.Enable();
        }

        private void ToggleDebug(InputAction.CallbackContext ctx)
        {
            if (Current == DebugControls)
            {
                SetInputMode(InputModes.Gameplay);
                return;
            }
            SetInputMode(InputModes.Debug);
        }
    }
}
