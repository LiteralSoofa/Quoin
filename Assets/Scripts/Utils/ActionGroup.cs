using CardActions;

namespace Utils
{
    [System.Serializable]
    public class ActionGroup
    {
        public ICardAction RoundStartAction; 
        public ICardAction RoundEndAction;
        public ICardAction TickAction; 
    }
}