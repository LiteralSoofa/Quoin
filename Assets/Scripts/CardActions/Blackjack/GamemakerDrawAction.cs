namespace CardActions.Blackjack
{
    public class GamemakerDrawAction : BlackjackAction
    {
        private const int MIN_SCORE = 21;
        private const int MAX_SCORE = 42;
        
        
        public override void Invoke()
        {
            gamemode.TargetScore = gamemode.RNG.Next(MIN_SCORE, MAX_SCORE + 1);
            print("Setting target score to " + gamemode.TargetScore);
        }
    }
}