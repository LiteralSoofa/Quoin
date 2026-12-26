using System;
using Gamemodes;
using TMPro;
using UnityEngine;

namespace UI
{
    public class BlackjackTargetTextController : MonoBehaviour
    {
        [SerializeField] private BlackjackGamemode gamemode;
        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private string format = "Target score: {0}";

        private void Awake()
        {
            gamemode.TargetScoreChanged += OnTargetScoreChanged;
            OnTargetScoreChanged(gamemode.TargetScore);
        }

        private void OnTargetScoreChanged(int score)
        {
            string result = string.Format(format, score);
            text.text = result;
        }
    }
}