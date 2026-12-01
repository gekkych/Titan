using Code.Entity.Enemy;
using UnityEngine;

namespace Code.Core
{
    public class EnemyDBData : MonoBehaviour
    {
        public EnemyPrefabs DB { get; private set; }

        public void Init(EnemyPrefabs ep)
        {
            DB = ep;
        }
    }
}