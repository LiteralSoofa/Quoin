using System.Collections.Generic;
using Cards;

namespace Decks
{
    public interface IDeck
    {
        public List<Card> DrawCard(int number);
        public void Shuffle(System.Random random);
        
    }
}