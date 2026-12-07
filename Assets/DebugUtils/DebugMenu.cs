using Code.Core;
using Code.Core.Controls;
using Code.Core.FSM;
using Code.GameSession;
using UnityEngine;

namespace DebugUtils
{
    public class DebugMenu : MonoBehaviour
    {
        private Service _s;
        private GameFSM _fsm;
        private InputModeController _input;

        private SpawnEnemyDebug _spawnerDebug;

        public void Initialize(Service s)
        {
            _s = s;
            _fsm = _s.Get<GameFSM>();
            _input = _s.Get<InputModeController>();
            
            var a = gameObject.AddComponent<SpawnEnemyDebug>();
            a.Init(_s, _input);
            _spawnerDebug = a;
        }

        public void StartGameSession(GameSessionContext ctx)
        {
            _spawnerDebug.StartGame(ctx);
        }

        public void EndGameSession()
        {
            _spawnerDebug.EndGame();
        }

        private void OnGUI()
        {
            if (_input.CurrentMode != InputModes.Debug) return;
            DebugLabel();
            FSMMenu();
            
        }

        private void DebugLabel()
        {
            GUILayout.BeginArea(new Rect(10, 10, Screen.width - 20, Screen.height - 20));
            GUILayout.Label("Debug Menu");
            GUILayout.EndArea();
        }

        private void FSMMenu()
        {
            GUILayout.BeginArea(new Rect(10, Screen.height-200, 220, 200));
            string label = _fsm.Current switch
            {
                MainMenuState mms => "Main Menu",
                GameSessionState gss => "Game Session",
                _ => "ERROR"
            };
            GUILayout.Label(label);
            GUILayout.EndArea();
        }
    }
}