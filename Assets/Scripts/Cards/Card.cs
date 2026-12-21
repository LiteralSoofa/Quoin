using System;
using System.Collections;
using Enums;
using Scriptables;
using UnityEngine;

namespace Cards
{
    public abstract class Card : MonoBehaviour
    {
        #region Constants
        
        private const float FLIP_DURATION = .2f;
        
        #endregion
        
        #region Fields
        
        protected int value = 1;
        protected CardType type = CardType.None;
        protected bool isPickable = true;
        
        #endregion
        
        #region Serialized Fields
        
        [SerializeField] protected CardSpriteDB spriteDB;
        [SerializeField] protected SpriteRenderer spriteRenderer;
        [SerializeField] protected Collider2D collider;
        
        #endregion
        
        #region Properties
        
        public virtual int Value
        {
            get => value;
            set
            {
                this.value = value;
                spriteRenderer.sprite = spriteDB.GetSprite(this);
            }
        }
        
        public virtual CardType Type { get => type;
            set
            {
                type = value;
                spriteRenderer.sprite = spriteDB.GetSprite(this);
            }
        }
        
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
        
        #endregion

        #region Events

        public event Action<bool> Flipped;

        #endregion
        
        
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