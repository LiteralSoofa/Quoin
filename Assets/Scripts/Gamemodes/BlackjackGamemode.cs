using System;
using System.Collections;
using Animations;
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
        
        #region Fields

        private int targetScore = 21;
        
        #endregion
        
        #region Serialized Fields

        [SerializeField] public BlackjackDeck deck;
        [SerializeField] public BlackjackHand hand;
        [SerializeField] public BlackjackHand dealerHand;

        #endregion

        #region Properties
        
        public GameState State { get; private set; } = GameState.None;
        public System.Random RNG { get; } = new();
        
        public int TargetScore {
            get => targetScore;
            set
            {
                targetScore = value;
                TargetScoreChanged?.Invoke(value);
            }
        }
        
        public int DealerThreshold => TargetScore - 4;
        
        #endregion
        
        #region Events
        
        public event Action<IGamemode> RoundStarted;
        public event Action<IGamemode> RoundEnded;
        public event Action<int> TargetScoreChanged;
        
        public UnityEvent GameEnding;
        public UnityEvent<EndType> GameEnded;
        
        #endregion


        private void Awake()
        {
            deck.Gamemode = this;
            hand.Gamemode = this;
            dealerHand.Gamemode = this;
            
            deck.Initialize();
            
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

        public void SetupCardActions(Card card)
        {
            card.blackjackActions.RoundStartAction?.SetGamemode(this);
            card.RoundStartAction = card.blackjackActions.RoundStartAction;
                    
            card.blackjackActions.RoundEndAction?.SetGamemode(this);
            card.RoundEndAction = card.blackjackActions.RoundEndAction;
                    
            card.blackjackActions.DrawAction?.SetGamemode(this);
            card.DrawAction = card.blackjackActions.DrawAction;
                    
            card.blackjackActions.TickAction?.SetGamemode(this);
            card.TickAction = card.blackjackActions.TickAction;
        }
        
        public IEnumerator StandRoutine()
        {
            if (State != GameState.None) yield break;
            
            State = GameState.Ending;
            GameEnding?.Invoke();
            
            // Flip hidden dealer card
            yield return dealerHand.cards[0].Flip(true);
            
            // Dealer hits till 17 or greater
            while (dealerHand.CalculateValue() < DealerThreshold)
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

                foreach (Card c in hand.cards)
                {
                    c.blackjackActions.RoundStartAction?.Invoke();
                }
                
                yield break;
            }

            yield return trtHand.AddCard(cards[0]);
            yield return trtHand.cards[^1]?.Flip(showCard);
            trtHand.cards[^1]?.TryCallDrawAction();
            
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
                    foreach (Card c in hand.cards)
                    {
                        c.blackjackActions.RoundStartAction?.Invoke();
                    }
                    break;
                case GameState.End:
                    State = GameState.End;
                    break;
                case GameState.Drawing:
                    State = GameState.None;
                    foreach (Card c in hand.cards)
                    {
                        if (c.blackjackActions.RoundStartAction != null)
                        {
                            c.blackjackActions.RoundStartAction.Invoke();
                            break;
                        }
                    }
                    break;
            }

            if (hand.CalculateValue() > TargetScore)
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


            if (playerScore > TargetScore)
            {
                ScreenMessageManager.PushMessage("BUSTED!", 3);
                ending = EndType.Lose;
            }
            else if (dealerScore > TargetScore)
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