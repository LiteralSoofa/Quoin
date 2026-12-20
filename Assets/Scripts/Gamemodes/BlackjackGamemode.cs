using System.Collections;
using UnityEngine;
using Decks;
using Enums;
using Hands;
using UnityEngine.Events;

namespace Gamemodes
{
    public class BlackjackGamemode : MonoBehaviour, IGamemode
    {
        [SerializeField] public BlackjackDeck deck;
        [SerializeField] public BlackjackHand hand;
        [SerializeField] public BlackjackHand dealerHand;
        
        public UnityEvent<bool> GameEnded;
        public GameState State { get; private set; } = GameState.None;
        public System.Random RNG { get; } = new System.Random();

        private void Awake()
        {
            deck.RNG = RNG;
            deck.Gamemode = this;
            hand.RNG = RNG;

            hand.ValueChanged += OnPlayerValueChanged;
            dealerHand.ValueChanged += OnDealerValueChanged;
        }

        private void Start()
        {
            DrawCardForPlayer();
            DrawCardForDealer(false);
            DrawCardForPlayer();
            DrawCardForDealer(true);
        }
        
        
        private void OnDealerValueChanged(int obj)
        {
            
        }

        private void OnPlayerValueChanged(int value)
        {
            if (value > 21)
            {
                EndGame();
            }
        }

        public void DrawCardForDealer(bool show)
        {
            StartCoroutine(DrawCardForDealerRoutine(show));
        }

        private IEnumerator DrawCardForDealerRoutine(bool show)
        {
            switch (State)
            {
                case GameState.End:
                    yield break;
                case GameState.Drawing:
                    while (State == GameState.Drawing)
                    {
                        yield return null;
                    }
                    break;
            }

            var cards = deck.DrawCard(1);
            if (cards == null) yield break;

            State = GameState.Drawing;
            yield return dealerHand.AddCard(cards[0]);
            dealerHand.cards[^1]?.Flip(show);

            
            if (State != GameState.End)
            {
                State = GameState.None;
            }
        }

        public void DrawCardForPlayer()
        {
            StartCoroutine(DrawCardForPlayerRoutine());
        }
        
        private IEnumerator DrawCardForPlayerRoutine()
        {
            switch (State)
            {
                case GameState.End:
                    yield break;
                case GameState.Drawing:
                    while (State == GameState.Drawing)
                    {
                        yield return null;
                    }
                    break;
            }

            var cards = deck.DrawCard(1);
            if (cards == null) yield break;

            State = GameState.Drawing;
            
            yield return hand.AddCard(cards[0]);
            print(hand.cards.Count);
            hand.cards[^1]?.Flip(true);
            
            if (State != GameState.End)
            {
                State = GameState.None;
            }
        }
        
        public void EndGame()
        {
            bool won = hand.CalculateValue() <= 21;
            State = GameState.End;
            GameEnded?.Invoke(won);
        }
    }
}