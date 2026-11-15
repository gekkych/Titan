using Code.Player;
using UnityEngine;

namespace Code.Core
{
    public class PlayerDBData : MonoBehaviour
    {
        public PlayerDB DB { get; private set;  }

        public void Init(PlayerDB playerDB)
        {
            DB =  playerDB;
        }
    }
}