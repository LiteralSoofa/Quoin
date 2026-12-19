using System.Collections.Generic;
using Cards;

namespace Decks
{
    public interface IDeck
    {
        public List<ICard> DrawCard(int number);
        public void Shuffle(System.Random random);
        
    }
}