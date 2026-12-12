using System.Linq;
using Code.Battle.DrawSystem;
using Code.Core.RandomService;
using Code.Entity;
using Code.Entity.Targets;
using Code.GameSession;
using Code.GameSession.SessionFSM;
using Code.Player;
using DebugUtils;

namespace Code.Core.FSM
{
    //I DON'T LIKE THAT ALL OF GAME_SESSION INITIALIZATION LIVES HERE
    //SHOULD LOOK UP FOR DECENT PATTERNS
    public class GameSessionState : IGameState
    {
        private readonly Service _service;
        public GameSessionContext Context { get; private set; }
        public GameSessionState(Service s)
        {
            _service = s;
        }
        public void Enter()
        {
            GameSessionContext ctx = new(_service);
            _service.Get<RandomProvider>().StartSession();
            var drawingSystem = new DrawingSystem();
            ctx.Register(drawingSystem);
            var targetProvider = new TargetProvider();
            ctx.Register(targetProvider);
            var playerPlaceholder = _service.Get<DBProvider>().Players.players.First();
            var bus = new EventBus();
            ctx.Register(bus);
            
            var enemyManager = new EnemyManager();
            enemyManager.Initialize(ctx);
            ctx.Register(enemyManager);

            ctx.Register(new PlayerService(bus)
            {
                SelectedPlayer = playerPlaceholder,
                TargetProvider = targetProvider
            });

            var sessionFSM = new SessionFSM() { Current = SessionState.Gameplay };
            ctx.Register(sessionFSM);
            
            _service.Get<DebugMenu>().StartGameSession(ctx);
            
            Context = ctx;
            _service.Get<SceneLoader>().LoadScene("GameSession", ctx);
        }

        public void Exit()
        {
            _service.Get<RandomProvider>().EndSession();
            _service.Get<DebugMenu>().EndGameSession();
        }
    }
}