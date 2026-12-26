using Enums;
using Scriptables;
using UnityEngine;

namespace Cards
{
    public class StandardCard : Card
    {
        private int value = 1;
        private CardType type =  CardType.Heart;
        
        
        [SerializeField] protected CardSpriteDB spriteDB;

        
        public override int Value
        {
            get => value;
            set
            {
                this.value = value;
                spriteRenderer.sprite = spriteDB.GetSprite(this);
            }
        }

        public override CardType Type
        {
            get => type;
            set
            {
                this.type = value;
                spriteRenderer.sprite = spriteDB.GetSprite(this);
            }
        }
        
        private void Awake()
        {
            spriteRenderer.sprite = spriteDB.GetSprite(this);
        }
    }
}