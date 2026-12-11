using System;
using System.Collections.Generic;
using Enums;
using Scriptables;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Cards
{
    public class StandardCard : MonoBehaviour, ICard
    {
        [SerializeField] private CardSpriteDB spriteDB;
        [SerializeField] private SpriteRenderer spriteRenderer;
        public int Value { get; set; } = 1;
        public CardType Type { get; set; } = CardType.Heart;
        private void Awake()
        {
            spriteRenderer.sprite = spriteDB.GetSprite(this);
        }

        private float timePassed = 0;
        private void Update()
        {
            timePassed += Time.deltaTime;

            if (timePassed >= 1)
            {
                Value = Random.Range(1, 14);
                Type = (CardType)Random.Range(1, 5);
                spriteRenderer.sprite = spriteDB.GetSprite(this);
                timePassed = 0;
            }
        }
    }
}