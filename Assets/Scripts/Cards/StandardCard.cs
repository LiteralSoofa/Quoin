using System.Collections;
using Enums;
using Scriptables;
using UnityEngine;

namespace Cards
{
    public class StandardCard : MonoBehaviour, ICard
    {
        private const float FLIP_DURATION = .2f;
        [SerializeField] private CardSpriteDB spriteDB;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Collider2D collider;

        private int value = 1;
        public int Value
        {
            get => value;
            set
            {
                this.value = value;
                spriteRenderer.sprite = spriteDB.GetSprite(this);
            }
        }

        private CardType type = CardType.Heart;
        public CardType Type
        {
            get => type;
            set
            {
                type = value;
                spriteRenderer.sprite = spriteDB.GetSprite(this);
            }
        }
        
        private bool isPickable = true;
        public bool IsPickable
        {
            get => isPickable;
            set
            {
                isPickable = value;
                collider.enabled = value;
            }
        }

        public void Show()
        {
            StartCoroutine(ShowAnimation());
        }

        private IEnumerator ShowAnimation()
        {
            float elapsed = 0;
            Quaternion startRotation = transform.rotation;
            
            while (elapsed < FLIP_DURATION)
            {
                elapsed += Time.deltaTime;

                float t = elapsed / FLIP_DURATION;
                t = Mathf.SmoothStep(0f, 1f, t);

                transform.rotation = Quaternion.Lerp(startRotation, Quaternion.Euler(0f, 0f, 0f), t);
                yield return null;
            }
        }
        
        
        public void Hide()
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }

        private void Awake()
        {
            spriteRenderer.sprite = spriteDB.GetSprite(this);
        }

    }
}