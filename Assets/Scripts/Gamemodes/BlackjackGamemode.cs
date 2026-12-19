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
            DrawCard();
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

        public void DrawCard()
        {
            StartCoroutine(DrawCardRoutine());
        }

        private IEnumerator DrawCardRoutine()
        {
            switch (State)
            {
                case GameState.End:
                    yield break;
                case GameState.Drawing:
                    yield return null;
                    break;
            }

            var cards = deck.DrawCard(2);
            if (cards == null) yield break;

            State = GameState.Drawing;
            
            yield return hand.AddCard(cards[0]);
            yield return dealerHand.AddCard(cards[1]);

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