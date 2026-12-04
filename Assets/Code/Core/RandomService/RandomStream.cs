using TMPro.EditorUtilities;
using UnityEngine;

namespace Code.Core.RandomService
{
    public sealed class RandomStream
    {
        private System.Random _random;
        private int _seed;
        public int Seed => _seed;

        public RandomStream(int seed)
        {
            _seed = seed;
            _random = new System.Random(seed);
        }

        public void SetSeed(int seed)
        {
            _seed = seed;
            _random = new System.Random(seed);
        }

        public float Random01() => (float)_random.NextDouble();
        public int RangeInt(int min, int max) => _random.Next(min, max);
        public float RangeFloat(float min, float max) => min + Random01() * (max - min);
        public bool Chance(float prob) => Random01() < prob;

        public Vector2 InsideUnitCircle()
        {
            var angle = Random01() * Mathf.PI * 2f;
            var radius = Mathf.Sqrt(Random01());
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }
    }
}