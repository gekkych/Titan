using Code.Core;
using Code.GameSession;
using UnityEngine;

namespace Code.Battle.DrawSystem
{
    public class TestDrawer : MonoBehaviour, ILocatorInit<GameSessionContext>
    {
        private GameSessionContext _ctx;
        private DrawingSystem _draw;

        private Texture2D _debugTex;
        private bool _wasInit;

        public void Initialize(GameSessionContext l)
        {
            _ctx = l;
            _draw = _ctx.Get<DrawingSystem>();
            InitTex();
            _wasInit = true;
        }

        private void InitTex()
        {
            _debugTex = new Texture2D(8, 8);
            var color = Color.blueViolet;
            var pixels = new Color[8 * 8];
            for (int i = 0; i < pixels.Length; ++i)
            {
                pixels[i] = color;
            }
            _debugTex.SetPixels(pixels);
            _debugTex.Apply();
        }

        private void OnGUI()
        {
            if(!_wasInit) return;
            if(!_draw.Drawing) return;

            foreach (var p in _draw.Resampled)
            {
                GUI.DrawTexture(new Rect(new Vector2(p.x, Screen.height-p.y), new Vector2(16, 16)), _debugTex);
            }
        }
    }
}
