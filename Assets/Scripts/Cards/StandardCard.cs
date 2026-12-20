using Enums;

namespace Cards
{
    public class StandardCard : Card
    {
        public StandardCard()
        {
            type = CardType.Heart;
            value = 1;
        }
        
        private void Awake()
        {
            spriteRenderer.sprite = spriteDB.GetSprite(this);
        }
    }
}