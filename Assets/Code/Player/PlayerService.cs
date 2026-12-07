using Code.Entity.Targets;
using Code.GameSession;
using UnityEngine;

namespace Code.Player
{
    public class PlayerService
    {
        private EventBus _eventBus;
        public PlayerDef SelectedPlayer { get; init; }
        public TargetProvider TargetProvider { get; init; }
        private Transform _transform;
        
        public PlayerService(EventBus eventBus) => _eventBus = eventBus;

        public Transform Transform
        {
            get => _transform;
            set
            {
                if (_transform == value) return;
                _transform = value;
                TargetProvider.Player = _transform;
            }
        }

        public bool IsReady => _transform != null;
    }
}