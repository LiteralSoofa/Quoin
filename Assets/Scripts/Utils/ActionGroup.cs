using CardActions;

namespace Utils
{
    [System.Serializable]
    public class ActionGroup<T> where T : ICardAction
    {
        public T RoundStartAction; 
        public T RoundEndAction;
        public T DrawAction;
        public T TickAction; 
    }
}