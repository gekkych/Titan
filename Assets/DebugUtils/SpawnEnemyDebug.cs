using System.Linq;
using Code.Core;
using Code.Core.Controls;
using Code.Core.FSM;
using Code.Entity;
using Code.GameSession;
using Code.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DebugUtils
{
    public class SpawnEnemyDebug : MonoBehaviour
    {
        private bool _started;
        private Service _s;
        private GameSessionContext _ctx;
        private bool _gameSession;
        private InputModeController _input;
        private InputActionMap _inputMap;

        public void Init(Service s, InputModeController c)
        {
            _s = s;
            _input = c;
            _inputMap = _input.DebugControls;
            _started = true;
            _inputMap.FindAction("SpawnEnemy").started += Spawn;
        }

        public void StartGame(GameSessionContext ctx)
        {
            _ctx = ctx;
            _gameSession = true;
        }

        public void EndGame()
        {
            _gameSession = false;
        }

        private void Spawn(InputAction.CallbackContext inputContext)
        {
            if (!_gameSession) return;
            var targetPos = _ctx.Get<PlayerService>().Transform.position + 5 * Vector3.up;
            _ctx.Get<EnemyManager>().Spawn("LABUBU", targetPos.x, targetPos.y);
        }

        private void OnDisable()
        {
            _started = false;
        }
    }
}