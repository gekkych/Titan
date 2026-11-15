using Code.Core;
using Code.GameSession;
using Code.GameSession.Events;
using Code.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Code.Camera
{
    public class CameraController : MonoBehaviour, ILocatorInit<GameSessionContext>
    {
        [SerializeField] private CinemachineCamera cam;
        [SerializeField] private float size;
        private GameSessionContext _context;
        private PlayerService _player;
        private Transform _target;

        private void Update()
        {
            if (size == 0) return;
            cam.Lens.OrthographicSize = size;
        }

        public void Initialize(GameSessionContext l)
        {
            _context = l;
            var ps = _context.Get<PlayerService>();
            cam.Follow = ps.Transform;
            _context.Get<EventBus>().Subscribe<PlayerTransformChanged>(HandlePlayerChanged);
        }

        private void OnDisable() => _context.Get<EventBus>().Unsubscribe<PlayerTransformChanged>(HandlePlayerChanged);

        private void HandlePlayerChanged(PlayerTransformChanged e)
        {
            cam.Follow = e.NewTransform;
        }
    }
}