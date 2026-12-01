using System.Linq;
using Code.Core;
using Code.Core.Controls;
using Code.Core.FSM;
using Code.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DebugUtils
{
    public class SpawnEnemyDebug : MonoBehaviour
    {
        private bool _started;
        private Service _s;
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

        private void Spawn(InputAction.CallbackContext ctx)
        {
            if (_s.Get<GameFSM>().Current is GameSessionState state)
            {
                var gameContext = state.Context;
                if (gameContext == null) return;
                var targetPos = gameContext.Get<PlayerService>().Transform.position + 5 * Vector3.up;
                var toSpawn = gameContext.Get<EnemyDBData>().DB.Prefabs.First().Prefab;
                Instantiate(toSpawn, targetPos, Quaternion.identity);
            }
        }

        private void OnDisable()
        {
            _started = false;
        }
    }
}