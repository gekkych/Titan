using System.Linq;
using Code.Core.RandomService;
using Code.GameSession;
using Code.Player;

namespace Code.Core.FSM
{
    //I DON'T LIKE THAT ALL OF GAME_SESSION INITIALIZATION LIVES HERE
    //SHOULD LOOK UP FOR DECENT PATTERNS
    public class GameSessionState : IGameState
    {
        private Service _service;
        public GameSessionContext Context { get; private set; }
        public GameSessionState(Service s)
        {
            _service = s;
        }
        public void Enter()
        {
            GameSessionContext ctx = new(_service);
            _service.Get<RandomProvider>().StartSession();
            var playerPlaceholder = _service.Get<PlayerDBData>().DB.players.First();
            var bus = new EventBus();
            ctx.Register(bus);
            ctx.Register(new PlayerService(bus){ SelectedPlayer = playerPlaceholder });
            
            Context = ctx;
            _service.Get<SceneLoader>().LoadScene("GameSession", ctx);
        }

        public void Exit()
        {
            _service.Get<RandomProvider>().EndSession();
        }
    }
}