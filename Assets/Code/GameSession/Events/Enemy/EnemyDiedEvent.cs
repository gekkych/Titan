using Code.GameSession.Events.EventInterface;

namespace Code.GameSession.Events.Enemy
{
    public struct EnemyDiedEvent : IDiedEvent
    {
        public long ID { get; private set; }

        public EnemyDiedEvent(long id)
        {
            ID = id; 
        }
    }
}