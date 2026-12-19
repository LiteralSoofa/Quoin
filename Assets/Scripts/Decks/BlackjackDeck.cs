using System;
using System.Collections.Generic;
using Cards;
using Enums;
using Gamemodes;
using Scriptables;
using Unity.VisualScripting;
using UnityEngine;
using Utils;
using Random = System.Random;

namespace Decks
{
    public class BlackjackDeck : MonoBehaviour, IDeck, IInteractable
    {
        [SerializeField] private DeckCardTypes cardTypes;
        private readonly List<ICard> cards = new();
        public Random RNG { get; set; }
        public BlackjackGamemode Gamemode { get; set; }
        
        private void Awake()
        {
            for (int i = 0; i < 52; i++)
            {
                GameObject cardPrefab = cardTypes.cardPrefabs[RNG.Next(cardTypes.cardPrefabs.Count)];
                GameObject cardObj = Instantiate(cardPrefab, transform);
                ICard card = cardObj.GetComponent<ICard>();
                card.Type = (CardType)RNG.Next(1, 5);
                card.Value = RNG.Next(1, 14);
                AddCard(card);
            }
        }


        public void AddCard(ICard card)
        {
            cards.Add(card);
            MonoBehaviour cardObj = (MonoBehaviour)card;
            cardObj.transform.SetParent(transform);
            cardObj.transform.localPosition = Vector3.right * cards.Count * .1f;
            cardObj.transform.localRotation = Quaternion.identity;
            card.IsPickable = false;
            card.Hide();
        }
        
        public List<ICard> DrawCard(int number)
        {
            if (number <= 0 || number > cards.Count) return null;

            List<ICard> result = new();

            for (int i = 0; i < number; i++)
            {
                result.Add(cards[^1]);
                cards[^1].IsPickable = true;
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

        public void Interact()
        {
            Gamemode.DrawCard();
        }
    }
}