using System;
using UnityEngine;
using Decks;
using Hands;

namespace Gamemodes
{
    public class BlackjackGamemode : MonoBehaviour, IGamemode
    {
        [SerializeField] public IDeck deck;
        [SerializeField] public IHand hand;
        public System.Random Random { get; } = new System.Random();

        private void Awake()
        {
        }
    }
}