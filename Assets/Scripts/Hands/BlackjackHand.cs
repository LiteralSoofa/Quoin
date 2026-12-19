using System;
using System.Collections;
using System.Collections.Generic;
using Cards;
using UnityEngine;
using Random = System.Random;

namespace Hands
{
    public class BlackjackHand : MonoBehaviour, IHand
    {
        private const float MOVE_DURATION = .5f;
        [SerializeField] private TextMesh textMesh;
        
        public event Action<int> ValueChanged;
        
        private readonly List<ICard> cards = new();
        public Random RNG { get; set; }

        private void Awake()
        {
            textMesh.text = $"Hand: {CalculateValue()}";
        }

        public int CalculateValue()
        {
            int value = 0;

            foreach (ICard card in cards)
            {
                value += card.Value;
            }

            return value;
        }

        public IEnumerator AddCard(ICard card)
        {
            cards.Add(card);
            
            MonoBehaviour cardObj = (MonoBehaviour)card;
            cardObj.transform.SetParent(transform, true);
            
            Vector3 start = cardObj.transform.localPosition;
            start.z = transform.position.z;
            cardObj.transform.localPosition = start;
            
            Vector3 newLocation = Vector3.right * (cards.Count - 1) * 1.1f;
            float elapsed = 0;

            while (elapsed < MOVE_DURATION)
            {
                elapsed += Time.deltaTime;

                float t = elapsed / MOVE_DURATION;
                t = Mathf.SmoothStep(0f, 1f, t);

                cardObj.transform.localPosition = Vector3.Lerp(start, newLocation, t);
                yield return null;
            }
            
            card.Show();
            int value = CalculateValue();
            textMesh.text = $"Hand: {value}";
            ValueChanged?.Invoke(value);
        }
    }
}