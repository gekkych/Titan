using UnityEngine;

namespace Code.Entity
{
    public class YSort : MonoBehaviour
    {
        [SerializeField] private Transform Foot;
        [SerializeField] private SpriteRenderer Sprite;

        private void LateUpdate()
        {
            if (!Foot || !Sprite) return;
            
            Sprite.sortingOrder = Mathf.RoundToInt(-Foot.position.y * 100f);
        }
    }
}