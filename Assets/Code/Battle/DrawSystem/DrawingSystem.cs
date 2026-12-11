using System.Collections.Generic;
using UnityEngine;

namespace Code.Battle.DrawSystem
{
    public class DrawingSystem
    {
        public List<Vector2> RawStroke { get; } = new();
        public List<Vector2> Resampled { get; } = new();
        public bool Drawing { get; private set; }

        private StrokeResampler _resampler;
        private int _addedCounter;
        private float _rawLength;

        public DrawingSystem()
        {
            _resampler = new StrokeResampler();
        }
        
        public void StartStroke()
        {
            RawStroke.Clear();
            Resampled.Clear();
            _addedCounter = 0;
            _rawLength = 0;
            Drawing = true;
        }

        public void AddPoint(Vector2 p)
        {
            _rawLength += RawStroke.Count == 0 ? 0 : Vector2.Distance(RawStroke[^1], p);
            
            RawStroke.Add(p);
            _addedCounter++;

            if (_addedCounter % 5 == 0) _resampler.Resample(RawStroke, Resampled, 9);
        }

        public void EndStroke()
        {
            Debug.Log(RawStroke);
            _addedCounter = 0;
            _rawLength = 0;
            Drawing = false;
        }
    }
}
