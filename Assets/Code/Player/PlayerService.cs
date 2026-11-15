using System;
using Code.GameSession;
using Code.GameSession.Events;
using UnityEngine;

namespace Code.Player
{
    public class PlayerService
    {
        private EventBus _eventBus;
        public PlayerDef SelectedPlayer { get; init; }
        private Transform _transform;
        
        public PlayerService(EventBus eventBus) => _eventBus = eventBus;

        public Transform Transform
        {
            get => _transform;
            set
            {
                if (_transform == value) return;
                _transform = value;
                _eventBus.Emit(new PlayerTransformChanged{NewTransform = _transform});
            }
        }

        public bool IsReady => _transform != null;
    }
}