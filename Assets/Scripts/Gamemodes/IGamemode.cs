using Decks;
using Hands;
using UnityEngine;
using Random = Unity.Mathematics.Random;


namespace Gamemodes
{
    public interface IGamemode
    {
        public IDeck Deck { get; }
        public IHand Hand { get; }
        public System.Random Random { get; }
    }
}