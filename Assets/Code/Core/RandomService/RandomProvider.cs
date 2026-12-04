using System;
using UnityEngine;

namespace Code.Core.RandomService
{
    public class RandomProvider : MonoBehaviour
    {
        [SerializeField] private bool useFixedAppSeed = false;
        [SerializeField] private int fixedAppSeed = 12345;
        
        public RandomStream App { get; private set; }
        public RandomStream Session { get; private set; }
        public bool HasSession => Session != null;

        public RandomStream Current => Session ?? App;

        public void Initialize() =>
            App = new RandomStream(useFixedAppSeed ? fixedAppSeed : GenerateSeed());

        public void Initialize(int seed) => 
            App = new RandomStream(seed);

        public RandomStream StartSession(int? seed = null)
        {
            Session = new RandomStream(seed ?? GenerateSeed());
            return Session;
        }

        public void EndSession()
        {
            Session = null;
        }

        private static int GenerateSeed()
        {
            return Guid.NewGuid().GetHashCode();
        }

        
        public float Random01() => Current.Random01();
        public int RangeInt(int min, int max) => Current.RangeInt(min, max);
        public float RangeFloat(float min, float max) => Current.RangeFloat(min, max);
        public bool Chance(float prob) => Current.Chance(prob);
        public Vector2 InsideUnitCircle() => Current.InsideUnitCircle();

    }
    
}