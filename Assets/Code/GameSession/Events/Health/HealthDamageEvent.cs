namespace Code.GameSession.Events.Health
{
    public struct HealthDamageEvent
    {
        public long Id { get; private set; }
        public float Damage { get; private set; }

        public HealthDamageEvent(long id, float damage)
        {
            Id = id; Damage = damage;
        }
    }
}