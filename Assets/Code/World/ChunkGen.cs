using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Core.RandomService;
using Code.GameSession;
using Code.GameSession.Events;
using Code.Player;
using UnityEngine;
using UnityEngine.Tilemaps;

//#TODO REDO ALL OF THIS. MAKE FLAT MAP AND STRUCTURE ABSTRACTION
public class ChunkGen : MonoBehaviour, ILocatorInit<GameSessionContext>
{
    private GameSessionContext _ctx;
    private RandomProvider _randomProvider;
    
    private Transform _player;
    
    public Tilemap waterMap, groundMap;
    public TileBase waterTile;
    public RuleTile groundTile;
    
    public int chunkSize = 16;
    public int loadRadius = 2;
    public int unloadRadius = 3;
    public float scale = 0.08f;
    [Range(0f, 1f)] public float landThreshold = 0.5f;

    private readonly HashSet<Vector2Int> _loaded = new();
    private Vector2Int _lastSeenChunk = new(int.MinValue, int.MinValue);
    private float _offX, _offY;

    public void Initialize(GameSessionContext gsc)
    {
        _ctx = gsc;
        _randomProvider = gsc.Get<RandomProvider>();
        InitializeRandom();
        _player = gsc.Get<PlayerService>().Transform;
        gsc.Get<EventBus>().Subscribe<PlayerTransformChanged>(UpdatePlayer);
    }
    
    private void InitializeRandom()
    {
        var rng = _randomProvider.Current;
        _offX = 100_000 + rng.RangeInt(0, 10_000);
        _offY = 100_000 + rng.RangeInt(0, 10_000);
    }

    private void UpdatePlayer(PlayerTransformChanged e) => _player = e.NewTransform;

    private void Update()
    {
        if (!_player) return;
        var cell = groundMap.WorldToCell(_player.position);
        var c = new Vector2Int(
            Mathf.FloorToInt((float)cell.x / chunkSize),
            Mathf.FloorToInt((float)cell.y / chunkSize));
        if (c == _lastSeenChunk) return;
        _lastSeenChunk = c;
        
        for (int dx = -loadRadius; dx <= loadRadius; dx++)
        for (int dy = -loadRadius; dy <= loadRadius; dy++)
        {
            var coord = new Vector2Int(c.x + dx, c.y + dy);
            if (_loaded.Add(coord)) GenerateChunk(coord);
        }
        
        var toUnload = _loaded.
            Where(coord => 
                Mathf.Max(Mathf.Abs(coord.x - c.x), Mathf.Abs(coord.y - c.y)) > unloadRadius).
            ToList();
        foreach (var coord in toUnload)
        {
            UnloadChunk(coord);
            _loaded.Remove(coord);
        }
    }

    private void GenerateChunk(Vector2Int chunkPos)
    {
        for (int x = 0; x < chunkSize; x++)
        for (int y = 0; y < chunkSize; y++)
        {
            int wx = chunkPos.x * chunkSize + x;
            int wy = chunkPos.y * chunkSize + y;
            var pos =  new Vector3Int(wx, wy, 0);
            
            waterMap.SetTile(pos, waterTile);
            float n = Mathf.PerlinNoise(wx * scale + _offX, wy * scale + _offY);
            if (n > landThreshold) groundMap.SetTile(pos, groundTile);
        }
    }

    private void UnloadChunk(Vector2Int chunkPos)
    {
        for (int x = 0; x < chunkSize; x++)
        for (int y = 0; y < chunkSize; y++)
        {
            int wx = chunkPos.x * chunkSize + x;
            int wy = chunkPos.y * chunkSize + y;
            var pos =  new Vector3Int(wx, wy, 0);
            waterMap.SetTile(pos, null);
            groundMap.SetTile(pos, null);
        }
    }
}
