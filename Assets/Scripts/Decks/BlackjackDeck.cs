using System;
using System.Collections.Generic;
using Cards;
using Enums;
using UnityEngine;
using Random = System.Random;

namespace Decks
{
    public class BlackjackDeck : MonoBehaviour, IDeck
    {
        [SerializeField] private List<ICard> cards;
        

        public List<ICard> DrawCard(int number)
        {
            if (number <= 0 || number > cards.Count) return null;

            List<ICard> result = new();

            for (int i = 0; i < number; i++)
            {
                result.Add(cards[^1]);
                cards.RemoveAt(cards.Count - 1);
            }

            return result;
        }

        public void Shuffle(Random random)
        {
            for (int i = 0; i < cards.Count; i++)
            {
                int trIdx =  random.Next(0, cards.Count);
                (cards[i], cards[trIdx]) = (cards[trIdx], cards[i]);
            }
        }
    }
}