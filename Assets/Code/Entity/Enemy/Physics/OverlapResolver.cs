using UnityEngine;

namespace Code.Entity.Enemy.Physics
{
    public class OverlapResolver : MonoBehaviour
    {
        [SerializeField] private EntityManager entityManager;
        [Range(0,1)] [SerializeField] private float overlap;
        [SerializeField] private float force;
        [SerializeField] private LayerMask layerMask;
        
        private Collider2D[] _colliders;

        private void Awake()
        {
            
        }
    }
}