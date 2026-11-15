namespace Code.Core.Controls.FSM
{
    public class MainMenuState : IGameState
    {
        private Service _service;

        public MainMenuState(Service s)
        {
            _service = s;
        }
        
        public void Enter()
        {
            SceneLoader loader = _service.Get<SceneLoader>();
            loader.LoadScene("MainMenu", _service);
        }

        public void Exit()
        {
            
        }
    }
}