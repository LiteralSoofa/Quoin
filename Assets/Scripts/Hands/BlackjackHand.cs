using System;
using System.Collections;
using System.Collections.Generic;
using Cards;
using TMPro;
using UnityEngine;
using Random = System.Random;

namespace Hands
{
    public class BlackjackHand : MonoBehaviour, IHand
    {
        private const float MOVE_DURATION = .5f;
        [SerializeField] private TextMeshPro textMesh;
        
        public event Action<int> ValueChanged;
        
        public readonly List<Card> cards = new();
        public Random RNG { get; set; }

        private void Awake()
        {
            textMesh.text = $"Hand: {CalculateValue()}";
        }

        public int CalculateValue()
        {
            int value = 0;
            int aceNum = 0;
            
            foreach (Card card in cards)
            {
                if (!card.IsShown) continue;
                
                
                if (card.IsFaceCard)
                {
                    value += 10;
                    continue;
                }

                if (card.Value == 1)
                {
                    aceNum++;
                    continue;
                }
                
                value += card.Value;
            }

            if (aceNum != 0)
            {
                int remaining = 21 - value;

                if (remaining >= 10 + aceNum)
                {
                    value += 10 + aceNum;
                }
                else
                {
                    value += aceNum;
                }
            }

            return value;
        }

        public IEnumerator AddCard(Card card)
        {
            cards.Add(card);
            card.Flipped += OnCardFlipped;
            card.transform.SetParent(transform, true);
            
            Vector3 start = card.transform.localPosition;
            start.z = transform.position.z;
            card.transform.localPosition = start;
            
            Vector3 newLocation = Vector3.right * ((cards.Count - 1) * 1.1f);
            float elapsed = 0;

            while (elapsed < MOVE_DURATION)
            {
                elapsed += Time.deltaTime;

                float t = elapsed / MOVE_DURATION;
                t = Mathf.SmoothStep(0f, 1f, t);

                card.transform.localPosition = Vector3.Lerp(start, newLocation, t);
                yield return null;
            }
            
            int value = CalculateValue();
            textMesh.text = $"Hand: {value}";
            ValueChanged?.Invoke(value);
        }

        private void OnCardFlipped(bool flip)
        {
            int value = CalculateValue();
            textMesh.text = $"Hand: {value}";
            ValueChanged?.Invoke(value);
        }
    }
}