using Code.Core;
using Code.Entity.Targets;
using Code.GameSession;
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
        private TargetProvider _targetProvider;
        private Transform _target;

        private void Update()
        {
            if (size == 0) return;
            cam.Lens.OrthographicSize = size;
            cam.Follow = _targetProvider.Player;
        }

        public void Initialize(GameSessionContext l)
        {
            _context = l;
            _targetProvider = _context.Get<TargetProvider>();
            cam.Follow = _targetProvider.Player;
        }
    }
}