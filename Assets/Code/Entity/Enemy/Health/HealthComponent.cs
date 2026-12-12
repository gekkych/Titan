using UnityEngine;

namespace Code.Entity.Enemy.Health
{
    public class HealthComponent
    {
        public long RootID { get; init; }
        private float health;
        
        public float Health
        {
            get => health;
            private set
            {
                if (_blocked) return;
                health = value;
            }
        }
        
        public float MaxHealth { get; private set; }

        private bool _blocked;

        public HealthComponent(float max)
        {
            Health = max;
            MaxHealth = max;
        }

        public HealthComponent(float curr, float max)
        {
            Health = curr;
            MaxHealth = max;
        }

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