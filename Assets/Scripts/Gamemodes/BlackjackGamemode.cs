using System;
using System.Collections;
using Cards;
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

        public UnityEvent GameEnding;
        public UnityEvent<EndType> GameEnded;
        public event Action<IGamemode> RoundStarted;
        public event Action<IGamemode> RoundEnded;
        
        #endregion


        private void Awake()
        {
            deck.RNG = RNG;
            deck.Gamemode = this;
            hand.RNG = RNG;

            deck.DeckEmptied += OnDeckEmptied;
        }

        private void OnDeckEmptied()
        {
            EndGame();
        }

        private void Start()
        {
            StartCoroutine(StartRoutine());
        }
        
        public void Hit()
        {
            if (State != GameState.None) return;
            DrawCard(hand, true);
        }
        
        public void Stand()
        {
            if (State != GameState.None) return;
            StartCoroutine(StandRoutine());
        }
        
        public IEnumerator StandRoutine()
        {
            if (State != GameState.None) yield break;
            
            State = GameState.Ending;
            GameEnding?.Invoke();
            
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
        
        public void EndGame()
        {
            StartCoroutine(EndGameRoutine());
        }
        
        private IEnumerator StartRoutine()
        {
            State = GameState.Starting;
            
            yield return DrawCard(hand, true);
            yield return DrawCard(dealerHand, false);
            yield return DrawCard(hand, true);
            yield return DrawCard(dealerHand,true);
            
            State = GameState.None;
        }
        
        private IEnumerator DrawCardRoutine(BlackjackHand trtHand, bool showCard)
        {
            switch (State)
            {
                case GameState.Starting:
                    break;
                case GameState.Ending:
                    break;
                case GameState.None:
                    RoundEnded?.Invoke(this);
                    State = GameState.Drawing;
                    break;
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
            if (cards == null)
            {
                State = GameState.None;
                RoundStarted?.Invoke(this);

                foreach (Card c in deck.cards)
                {
                    c.blackjackActions.RoundStartAction?.Invoke();
                }
                
                yield break;
            }

            yield return trtHand.AddCard(cards[0]);
            yield return trtHand.cards[^1]?.Flip(showCard);

            
            switch (State)
            {
                case GameState.Starting:
                    State = GameState.Starting;
                    break;
                case GameState.Ending:
                    State = GameState.Ending;
                    break;
                case GameState.None:
                    State = GameState.None;
                    RoundStarted?.Invoke(this);
                    foreach (Card c in deck.cards)
                    {
                        c.blackjackActions.RoundStartAction?.Invoke();
                    }
                    break;
                case GameState.End:
                    State = GameState.End;
                    break;
                case GameState.Drawing:
                    State = GameState.None;
                    foreach (Card c in deck.cards)
                    {
                        if (c.blackjackActions.RoundStartAction != null)
                        {
                            c.blackjackActions.RoundStartAction.Invoke();
                            break;
                        }
                    }
                    break;
            }

            if (hand.CalculateValue() > 21)
            {
                EndGame();
            }
        }

        private IEnumerator EndGameRoutine()
        {
            State = GameState.End;
            
            EndType ending;
            int playerScore = hand.CalculateValue();
            int dealerScore = dealerHand.CalculateValue();


            if (playerScore > 21)
            {
                ScreenMessageManager.PushMessage("BUSTED!", 3);
                ending = EndType.Lose;
            }
            else if (dealerScore > 21)
            {
                ScreenMessageManager.PushMessage("YOU WON!!", 3);
                ending = EndType.Win;
            }
            else if (playerScore > dealerScore)
            {
                ScreenMessageManager.PushMessage("YOU WON!!", 3);
                ending = EndType.Win;
            }
            else if (playerScore < dealerScore)
            {
                ScreenMessageManager.PushMessage("BUSTED!", 3);
                ending = EndType.Lose;
            }
            else
            {
                ScreenMessageManager.PushMessage("TIE!", 3);
                ending =  EndType.Tie;
            }
            
            yield return new WaitForSeconds(ENDGAME_DURATION);
            GameEnded?.Invoke(ending);
        }
    }
}