using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputModeController : MonoBehaviour
{

    [SerializeField] private InputActionAsset action;
    public InputActionMap SystemControls { get; private set; }
    public InputActionMap GameplayControls { get; private set; }
    public InputActionMap DebugControls { get; private set; }
    private bool _debugMode;
    public bool DebugMode => _debugMode;
    
    public event Action<bool> DebugModeChanged;

    public void Initialize(InputActionAsset input)
    {
        action = input;
        GameplayControls = action.FindActionMap("Gameplay");
        DebugControls = action.FindActionMap("Debug");
        SystemControls = action.FindActionMap("System");
        
        SystemControls.Enable();
        GameplayControls.Enable();
        DebugControls.Enable();
        
        SystemControls.FindAction("ToggleDebug").performed += ToggleDebug;
    }

    private void OnDestroy()
    {
        if (SystemControls == null) return;
        SystemControls.FindAction("ToggleDebug").performed -= ToggleDebug;
    }

    private void ToggleDebug(InputAction.CallbackContext ctx)
    {
        _debugMode = !_debugMode;

        if (_debugMode)
        {
            GameplayControls.Disable();
            DebugControls.Enable();
        }
        else
        {
            GameplayControls.Enable();
            DebugControls.Disable();
        }
        DebugModeChanged?.Invoke(_debugMode);
    }
}
