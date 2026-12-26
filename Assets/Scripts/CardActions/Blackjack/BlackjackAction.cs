using Gamemodes;
using UnityEngine;

namespace CardActions.Blackjack
{
    public abstract class BlackjackAction : MonoBehaviour, ICardAction
    {
        protected BlackjackGamemode gamemode;
        
        public abstract void Invoke();

        public void SetGamemode(BlackjackGamemode bj)
        {
            gamemode = bj;
        }
    }
}