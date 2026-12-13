using System;
using Code.GameSession;
using Code.GameSession.Events.EventInterface;
using UnityEngine;

namespace Code.Entity.Enemy.Health
{
    public class HealthComponent<T> where T : IDiedEvent
    {
        private EventBus _bus;
        private Func<T> _makeDied;
        
        public long RootID { get; init; }

        private float _health = 0;
        public float Health
        {
            get { return _health; }
            private set
            {
                if (_blocked) return;
                _health = value;
                if (_health <= 0) _bus?.Emit<T>(_makeDied());
            }
        }

        public float MaxHealth { get; private set; } = 0;

        private bool _blocked;

        public void Initialize(EventBus bus) => _bus = bus;

        public void SetMaxHealth(float max)
        {
            MaxHealth = max;
            Health = max;
        }
        public void SetDiedEvent(Func<T> die) => _makeDied = die;

        public float TakeDamage(float delta)
        {
            if (delta < 0) delta = 0;
            var damage = Mathf.Clamp(delta, 0, Health);
            Health -= damage;

            return delta - damage;
            //SIGNAL
        }

        public float Heal(float delta)
        {
            if (delta < 0) delta = 0;
            var heal = Mathf.Clamp(delta, 0, MaxHealth - Health);
            if (heal < 0) heal = 0;
            Health += heal;

            return delta - heal;
        }

        public void Overheal(float delta)
        {
            if (delta < 0) delta = 0;
            Health += delta;
        }

        public void SetBlock(bool b) => _blocked = b;
    }
}