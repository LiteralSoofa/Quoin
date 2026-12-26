using System;
using System.Collections;
using Animations;
using CardActions.Blackjack;
using Enums;
using Gamemodes;

using UnityEngine;
using Utils;

namespace Cards
{
    public abstract class Card : MonoBehaviour
    {
        #region Constants
        
        private const float FLIP_DURATION = .2f;
        
        #endregion
        
        #region Fields
        
        protected bool isPickable = true;
        
        #endregion
        
        #region Serialized Fields
        
        [SerializeField] private string description;
        
        [SerializeField] protected SpriteRenderer spriteRenderer;
        [SerializeField] protected Collider2D collider;

        [Header("Actions")]
        [SerializeField] public ActionGroup<BlackjackAction> blackjackActions;
        
        #endregion
        
        #region Properties
        
        public virtual int Value { get; set; }

        public virtual CardType Type { get; set; }

        public virtual bool IsPickable
        {
            get => isPickable;
            set
            {
                isPickable = value;
                collider.enabled = value;
            }
        }
        
        public virtual bool IsFaceCard { get; set; }
        public virtual bool IsShown { get; set; }
        public virtual string Description => description;
        public AnimationComponent ActionAnimation { get; private set; }
        
        #endregion

        #region Events

        public event Action<bool> Flipped;

        #endregion


        private void Awake()
        {
            ActionAnimation = gameObject.AddComponent<CardActionAnimation>();
        }

        public void SetupCardActions(IGamemode gamemode)
        {
            switch (gamemode)
            {
                case BlackjackGamemode bj:
                    blackjackActions.RoundStartAction?.SetGamemode(bj);
                    blackjackActions.RoundEndAction?.SetGamemode(bj);
                    blackjackActions.DrawAction?.SetGamemode(bj);
                    blackjackActions.TickAction?.SetGamemode(bj);
                    break;
            }
        }

        public void TryCallDrawAction()
        {
            if (blackjackActions.DrawAction)
            {
                ActionAnimation.Play();
                blackjackActions.DrawAction.Invoke();
            }
        }
        
        public virtual Coroutine Flip(bool show)
        {
            return StartCoroutine(FlipRoutine(show));
        }

        private IEnumerator FlipRoutine(bool show)
        {
            float elapsed = 0;
            Quaternion startRotation = transform.rotation;
            
            while (elapsed < FLIP_DURATION)
            {
                elapsed += Time.deltaTime;

                float t = elapsed / FLIP_DURATION;
                t = Mathf.SmoothStep(0f, 1f, t);

                transform.rotation = Quaternion.Lerp(startRotation, Quaternion.Euler(0f, show ? 0f : 180f, 0f), t);
                yield return null;
            }
            
            IsShown = show;
            Flipped?.Invoke(true);
        }
    }
}