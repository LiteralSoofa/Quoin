using System;
using UnityEngine;
using Decks;
using Hands;

namespace Gamemodes
{
    public class BlackjackGamemode : MonoBehaviour, IGamemode
    {
        public IDeck Deck { get; }
        public IHand Hand { get; }
        public System.Random Random { get; } = new System.Random();
    }
}