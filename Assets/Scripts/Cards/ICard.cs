using Enums;

namespace Cards
{
    public interface ICard
    {
        public int Value { get; }
        public CardType Type { get; }
    }
}