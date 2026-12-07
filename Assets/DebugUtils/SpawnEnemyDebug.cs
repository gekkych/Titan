using System.Collections;
using Code.Core;
using Code.Core.Controls;
using Code.Core.RandomService;
using Code.Entity;
using Code.Entity.Targets;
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

        private EnemyManager _enemies;
        private TargetProvider _targets;
        private RandomProvider _random;

        private bool _wave;
        private Coroutine _routine;

        public void Init(Service s, InputModeController c)
        {
            _s = s;
            _random = _s.Get<RandomProvider>();
            _input = c;
            _inputMap = _input.DebugControls;
            _started = true;
            _inputMap.FindAction("SpawnEnemy").started += Spawn;
            _inputMap.FindAction("ToogleWave").started += Wave;
        }

        private void Wave(InputAction.CallbackContext obj)
        {
            if (!_gameSession) return;
            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
                return;
            }

            _routine = StartCoroutine(Loop());
            return;

            IEnumerator Loop()
            {
                var wait = new WaitForSeconds(1f);
                while (true)
                {
                    yield return wait;
                    var player = _targets.Player.position;
                    var rng = _random.Current;
                    for (int i = 0; i < 3; ++i)
                    {
                        float angle = rng.RangeFloat(0f, Mathf.PI * 2f);
                        float dist = rng.RangeFloat(10f, 14f);
                        var pos = (Vector2)player + new Vector2(Mathf.Cos(angle)*dist, Mathf.Sin(angle) * dist);
                        _enemies.Spawn("LABUBU", pos.x, pos.y);
                    }
                }
            }
        }
        

        public void StartGame(GameSessionContext ctx)
        {
            _ctx = ctx;
            _targets = _ctx.Get<TargetProvider>();
            _enemies = _ctx.Get<EnemyManager>();
            _gameSession = true;
        }

        public void EndGame()
        {
            _gameSession = false;
        }

        private void Spawn(InputAction.CallbackContext inputContext)
        {
            if (!_gameSession) return;
            Debug.Log("TRY TO SPAWN ENEMY");
            var targetPos = _ctx.Get<PlayerService>().Transform.position + 5 * Vector3.up;
            _ctx.Get<EnemyManager>().Spawn("LABUBU", targetPos.x, targetPos.y);
        }
        
        

        private void OnDisable()
        {
            _started = false;
        }

        private void OnDestroy()
        {
            _inputMap.FindAction("SpawnEnemy").started -= Spawn;
            _inputMap.FindAction("ToogleWave").started -= Wave;
        }
    }
}