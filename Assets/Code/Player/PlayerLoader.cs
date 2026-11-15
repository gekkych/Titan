using Code.Core;
using Code.GameSession;
using UnityEngine;

namespace Code.Player
{
    public class PlayerLoader : MonoBehaviour, ILocatorInit<GameSessionContext>
    {
        private GameSessionContext _context;
        private PlayerService _player;
        
        public void Load(PlayerDef player)
        {
            var playerGameObject = Instantiate(player.Prefab, transform.position, transform.rotation);
            playerGameObject.GetComponent<PlayerMove>().Initialize(_context);
            _player.Transform = playerGameObject.transform;
        }

        public void Initialize(GameSessionContext l)
        {
            _context = l;
            _player = _context.Get<PlayerService>();
            Load(_player.SelectedPlayer);
            Destroy(gameObject);
        }
    }
}