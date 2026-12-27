using System;
using System.Collections.Generic;
using Cards;
using Enums;
using Gamemodes;
using Scriptables;
using UnityEngine;
using Utils;
using Random = System.Random;

namespace Decks
{
    public class BlackjackDeck : MonoBehaviour, IDeck, IInteractable
    {
        public readonly List<Card> cards = new();
        
        
        [SerializeField] private DeckCardTypes cardTypes;
        [SerializeField] private GameObject testCardPrefab;

        
        public Random RNG => Gamemode.RNG;
        public BlackjackGamemode Gamemode { get; set; }
        public int Count => cards.Count;
        
        
        public event Action DeckEmptied;
        

        public void Initialize()
        {
            for (int i = 0; i < 52; i++)
            {
                GameObject cardPrefab = cardTypes.cardPrefabs[RNG.Next(cardTypes.cardPrefabs.Count)];
                GameObject cardObj = Instantiate(cardPrefab, transform);
                Card card = cardObj.GetComponent<Card>();
                card.Type = (CardType)RNG.Next(1, 5);
                card.Value = RNG.Next(1, 14);
                card.IsFaceCard = card.Value >= 10;
                
                AddCard(card);
            }

            if (testCardPrefab)
            {
                GameObject testCard =  Instantiate(testCardPrefab, transform);
                Card c = testCard.GetComponent<Card>();
                Gamemode.SetupCardActions(c);
                AddCard(c);
            }
        }
        
        public void AddCard(Card card)
        {
            cards.Add(card);
            card.transform.SetParent(transform);
            card.transform.localPosition = Vector3.right * cards.Count * .01f;
            card.transform.localRotation = Quaternion.identity;
            card.IsPickable = false;
            card.Flip(false);
        }
        
        public List<Card> DrawCard(int number)
        {
            if (number <= 0 || number > cards.Count) return null;

            List<Card> result = new();

            for (int i = 0; i < number; i++)
            {
                result.Add(cards[^1]);
                cards[^1].IsPickable = true;
                cards.RemoveAt(cards.Count - 1);
            }

            if (cards.Count == 0) DeckEmptied?.Invoke();
            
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
            Gamemode.Hit();
        }
        
        public void DeleteCardAt(int index)
        {
            if (index < 0 || index >= cards.Count) return;
            
            Card card = cards[index];
            Destroy(card.gameObject);
            cards.RemoveAt(index);
        }
    }
}