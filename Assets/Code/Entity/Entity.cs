using UnityEngine;

namespace Code.Entity
{
    public class Entity : MonoBehaviour
    {
        public Rigidbody2D rb { get; private set; }
        public BoxCollider2D box { get; private set; }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            box = GetComponent<BoxCollider2D>();
        }
    }
    
}