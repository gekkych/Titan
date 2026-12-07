using System;
using Code.GameSession;
using UnityEngine;

namespace Code.Entity.Targets
{
    //#TODO REFACTOR LATER PLAYER SERVICE USAGES. USE TARGET PROVIDER AS API FOR OTHER CODE
    public class TargetProvider
    {
        private GameSessionContext _ctx;

        public Transform Player { get; set; }

        public Transform GetByType(Target type)
        {
            return type switch
            {
                Target.Player => Player,
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }
    }
}