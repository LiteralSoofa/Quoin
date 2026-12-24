using Gamemodes;

namespace CardActions.Blackjack
{
    public class DeckEater_Blackjack_RoundStartAction : BlackjackAction
    {
        public BlackjackGamemode gamemode;
        public override void Invoke()
        {
            gamemode.deck.DeleteCardAt(0);
            gamemode.deck.DeleteCardAt(1);
            gamemode.deck.DeleteCardAt(2);
            gamemode.deck.DeleteCardAt(3);
            gamemode.deck.DeleteCardAt(4);
            gamemode.deck.DeleteCardAt(5);
            gamemode.deck.DeleteCardAt(6);
            gamemode.deck.DeleteCardAt(7);
            gamemode.deck.DeleteCardAt(8);
            gamemode.deck.DeleteCardAt(9);
            gamemode.deck.DeleteCardAt(10);
            gamemode.deck.DeleteCardAt(11);
            gamemode.deck.DeleteCardAt(12);
            gamemode.deck.DeleteCardAt(13);
            gamemode.deck.DeleteCardAt(14);
            gamemode.deck.DeleteCardAt(15);
            gamemode.deck.DeleteCardAt(16);
            gamemode.deck.DeleteCardAt(17);
            gamemode.deck.DeleteCardAt(18);
            gamemode.deck.DeleteCardAt(19);
            gamemode.deck.DeleteCardAt(20);
        }
    }
}