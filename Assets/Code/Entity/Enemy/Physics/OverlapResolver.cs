using System.Collections.Generic;
using Code.Core;
using Code.GameSession;
using UnityEngine;

namespace Code.Entity.Enemy.Physics
{
    public class OverlapResolver : MonoBehaviour, ILocatorInit<GameSessionContext>
    {
        [SerializeField] private float radius = 0.4f;
        [SerializeField] private float strength = 6f;

        private EnemyManager _enemyManager;
        private readonly Dictionary<Vector2Int, List<EnemyRoot>> _grid = new();

        public void Initialize(GameSessionContext l)
        {
            _enemyManager = l.Get<EnemyManager>();
        }

        private static Vector2Int Cell(Vector2 p, float size) =>
            new(Mathf.FloorToInt(p.x / size), Mathf.FloorToInt(p.y / size));

        private void FixedUpdate()
        {
            if (_enemyManager == null || !_enemyManager.Ready) return;
            float min = radius * 2f;

            foreach (var l in _grid.Values) l.Clear();
            foreach (var e in _enemyManager.All)
            {
                if (!e.Ready) continue;
                var c = Cell(e.Controller.Position, min);
                if (!_grid.TryGetValue(c, out var list)) _grid[c] = list = new List<EnemyRoot>();
                list.Add(e);
            }

            float dt = Time.fixedDeltaTime;
            foreach (var a in _enemyManager.All)
            {
                if (!a.Ready) continue;
                var pa = a.Controller.Position;
                var c = Cell(pa, min);
                var push = Vector2.zero;
                
                for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (!_grid.TryGetValue(new Vector2Int(c.x+  dx, c.y + dy), out var list)) continue;
                    foreach (var b in list)
                    {
                        if (b == a) continue;
                        var d = pa - b.Controller.Position;
                        float sq = d.sqrMagnitude;
                        if (sq >= min * min) continue;
                        float dist = Mathf.Sqrt(sq);
                        var dir = dist > 1e-4f ? d / dist : (a.ID < b.ID ? Vector2.left : Vector2.right);
                        push += dir * (min - dist);
                    }
                }
                if (push != Vector2.zero) a.Controller.Nudge(push*strength*dt);
            }
        }
    }
}