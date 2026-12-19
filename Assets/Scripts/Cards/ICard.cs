using Enums;

namespace Cards
{
    public interface ICard
    {
        public int Value { get; set; }
        public CardType Type { get; set; }
        public bool IsPickable { get; set; }
        
        public void Show();
        public void Hide();
    }
}