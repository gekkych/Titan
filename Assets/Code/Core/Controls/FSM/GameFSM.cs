using UnityEngine;

namespace Code.Core.Controls.FSM
{
    
    public class GameFSM : MonoBehaviour
    {
        public IGameState Current { get; private set; }

        public void Initialize(IGameState first)
        {
            ChangeState(first);
        }

        public void ChangeState(IGameState state)
        {
            Current?.Exit();
            Current = state;
            Current.Enter();
        }
    }
}