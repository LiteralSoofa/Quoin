using UnityEngine;

namespace CardActions.Blackjack
{
    public abstract class BlackjackAction : MonoBehaviour, ICardAction
    {
        public virtual void Invoke()
        {
            throw new System.NotImplementedException();
        }
    }
}