namespace Code.GameSession.Events.Health
{
    public struct HealthHealEvent
    {
        public long Id { get; private set; }
        public float Heal { get; private set; }

        public HealthHealEvent(long id, float heal)
        {
            Id = id; Heal = heal;
        }
    }
}