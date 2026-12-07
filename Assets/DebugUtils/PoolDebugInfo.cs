using Code.Core.Controls;
using Code.Entity;
using Code.GameSession;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DebugUtils
{
    public class PoolDebugInfo : MonoBehaviour
    {
        private GameSessionContext _ctx;
        private bool _gameSession;
        private InputModeController _input;
        private InputActionMap _inputMap;

        private GUIStyle _style;

        private EnemyManager _manager;

        private bool _show;
        
        public void Init(InputModeController c)
        {
            _input = c;
            _inputMap = _input.DebugControls;
            _inputMap.FindAction("ShowPoolInfo").started += ToogleShow;
        }

        public void StartGame(GameSessionContext ctx)
        {
            _ctx = ctx;
            _manager = _ctx.Get<EnemyManager>();
            _gameSession = true;
        }

        public void EndGame() => _gameSession = false;

        private void OnGUI()
        {
            if (!_gameSession || !_show) return;

            _style ??= new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperCenter,
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.indigo}
            };
            int inUse = _manager.InUseCount;
            int free = _manager.NotUseCount;
            
            GUI.Label(new Rect(0, 10, Screen.width, 30),
                $"{inUse}/{inUse+free} | Free: {free},",
                _style);
        }

        private void ToogleShow(InputAction.CallbackContext obj)
        {
            _show = !_show;
        }

        private void OnDestroy()
        {
            _inputMap.FindAction("ShowPoolInfo").started -= ToogleShow;
        }
    }
}