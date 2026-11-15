using UnityEngine;

namespace Code.Player
{
    [CreateAssetMenu(menuName = "Player/PlayerDef")]
    public class PlayerDef : ScriptableObject
    {
        [Header("Name")]
        public string Name;
        [Header("Prefab")]
        public GameObject Prefab;
        [Header("SelectorIcon")]
        public Sprite Icon;
    }
}