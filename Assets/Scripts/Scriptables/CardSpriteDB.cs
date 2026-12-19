using System.Collections.Generic;
using Cards;
using Enums;
using UnityEngine;

namespace Scriptables
{
    [CreateAssetMenu(fileName = "CardSpriteDB", menuName = "Scriptables/CardSpriteDB")]
    public class CardSpriteDB : ScriptableObject
    {
        [SerializeField] public Dictionary<CardType, Dictionary<int, Sprite>> sprites;

        public Sprite GetSprite(ICard card)
        {
            return sprites[card.Type][card.Value];
        }
    }
}