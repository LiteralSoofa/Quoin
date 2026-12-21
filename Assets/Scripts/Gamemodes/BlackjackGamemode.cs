using System.Collections;
using UnityEngine;
using Decks;
using Enums;
using Hands;
using UI;
using UnityEngine.Events;

namespace Gamemodes
{
    public class BlackjackGamemode : MonoBehaviour, IGamemode
    {
        #region Constants

        private const float ENDGAME_DURATION = 4f;

        #endregion
        
        #region Serialized Fields

        [SerializeField] public BlackjackDeck deck;
        [SerializeField] public BlackjackHand hand;
        [SerializeField] public BlackjackHand dealerHand;

        #endregion

        #region Properties
        
        public GameState State { get; private set; } = GameState.None;
        public System.Random RNG { get; } = new System.Random();
        
        #endregion
        
        #region Events

        public UnityEvent<EndType> GameEnding;
        public UnityEvent<EndType> GameEnded;

        #endregion
        
        
        private void Awake()
        {
            deck.RNG = RNG;
            deck.Gamemode = this;
            hand.RNG = RNG;

            hand.ValueChanged += OnPlayerValueChanged;
            dealerHand.ValueChanged += OnDealerValueChanged;

            deck.DeckEmptied += OnDeckEmptied;
        }

        private void OnDeckEmptied()
        {
            EndGame();
        }

        private void Start()
        {
            DrawCard(hand, true);
            DrawCard(dealerHand, false);
            DrawCard(hand, true);
            DrawCard(dealerHand,true);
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

        public void Hit()
        {
            if (State != GameState.None) return;
            
            DrawCard(hand, true);
        }


        public void Stand()
        {
            StartCoroutine(StandRoutine());
        }
        
        
        public IEnumerator StandRoutine()
        {
            // Flip hidden dealer card
            yield return dealerHand.cards[0].Flip(true);
            
            // Dealer hits till 17 or greater
            while (dealerHand.CalculateValue() < 17)
            {
                yield return DrawCard(dealerHand, true);
            }
            
            EndGame();
        }
        
        public Coroutine DrawCard(BlackjackHand trtHand, bool showCard)
        {
            return StartCoroutine(DrawCardRoutine(trtHand, showCard));
        }

        private IEnumerator DrawCardRoutine(BlackjackHand trtHand, bool showCard)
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
            yield return trtHand.AddCard(cards[0]);
            yield return trtHand.cards[^1]?.Flip(showCard);

            
            if (State != GameState.End)
            {
                State = GameState.None;
            }
        }
        
        
        public void EndGame()
        {
            StartCoroutine(EndGameRoutine());
        }

        private IEnumerator EndGameRoutine()
        {
            State = GameState.End;
            
            EndType ending;
            int playerScore = hand.CalculateValue();
            int dealerScore = dealerHand.CalculateValue();
            

            if (playerScore <= 21)
            {
                if (playerScore == dealerScore)
                {
                    ScreenMessageManager.PushMessage("TIE!", 3);
                    ending =  EndType.Tie;
                }
                else if (playerScore > dealerScore)
                {
                    ScreenMessageManager.PushMessage("YOU WON!!", 3);
                    ending = EndType.Win;
                }
                else
                {
                    ScreenMessageManager.PushMessage("BUSTED!", 3);
                    ending = EndType.Lose;
                }
            }
            else
            {
                ScreenMessageManager.PushMessage("BUSTED!", 3);
                ending = EndType.Lose;    
            }
            
            GameEnding?.Invoke(ending);
            yield return new WaitForSeconds(ENDGAME_DURATION);
            GameEnded?.Invoke(ending);
        }
    }
}