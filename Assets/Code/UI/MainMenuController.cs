using Code.Core;
using Code.Core.Controls.FSM;
using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour, ILocatorInit<Service>
{
    private UIDocument uiDocument;
    private Button startButton;
    
    private Service _service;
    
    // ReSharper disable Unity.PerformanceAnalysis
    public void Initialize(Service s)
    {
       _service = s;
       InitializeUI();
    }

    private void InitializeUI()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        startButton = root.Q<Button>("START");

        if (startButton != null)
        {
            startButton.clicked += OnStartClicked;
        }
    }

    private void OnDisable()
    {
        if (startButton != null)
        {
            startButton.clicked -= OnStartClicked;
        }
    }

    private void OnStartClicked()
    {
        _service.Get<GameFSM>().ChangeState(new GameSessionState(_service));
    }
}
