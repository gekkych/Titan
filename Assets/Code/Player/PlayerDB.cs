using System.Collections.Generic;
using UnityEngine;

namespace Code.Player
{
    [CreateAssetMenu(menuName = "Player/PlayerDB")]
    public class PlayerDB : ScriptableObject
    {
        public List<PlayerDef> players;
    }
}