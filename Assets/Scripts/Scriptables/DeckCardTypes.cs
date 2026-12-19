using System.Collections.Generic;
using Cards;
using UnityEngine;

namespace Scriptables
{
    [CreateAssetMenu(fileName = "DeckCardTypes", menuName = "Scriptables/DeckCardTypes")]
    public class DeckCardTypes : ScriptableObject
    {
        [SerializeField] public List<GameObject> cardPrefabs;
    }
}