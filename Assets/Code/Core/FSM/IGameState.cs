namespace Code.Core.FSM
{
    public interface IGameState
    {
        void Enter();
        void Exit();
    }
}