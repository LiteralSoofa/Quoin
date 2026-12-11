using Decks;
using Hands;
using UnityEngine;
using Random = Unity.Mathematics.Random;


namespace Gamemodes
{
    public interface IGamemode
    {
        public System.Random Random { get; }
    }
}