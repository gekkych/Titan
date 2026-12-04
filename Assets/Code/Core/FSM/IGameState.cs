namespace Code.Core.FSM
{
    public interface IGameState
    {
        //MAKE THEM COMPOSITIONAL
        //SO I DON'T HAVE TO UNLOAD GAME SESSION TO OPEN PAUSE SCREEN
        //OR DON'T MAKE THEM COMPOSITIONAL
        //THEN PAUSE IS GAME SESSION SUB-STATE AND IT SHOULDN'T BE GLOBAL FSM CONCERN
        void Enter();
        void Exit();
    }
}