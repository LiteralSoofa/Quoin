using System.Collections;
using Animations;
using TMPro;
using UnityEngine;

namespace UI
{
    public class ScreenMessageController : MonoBehaviour
    {
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private AnimationComponent popAnimation;
        [SerializeField] private AnimationComponent shrinkAnimation;

        
        public string Text
        {
            set => messageText.text = value;
        }

        public float Duration { get; set; } = 3;

        
        public void Show()
        {
            StartCoroutine(Kill());
        }

        private IEnumerator Kill()
        {
            popAnimation.Play(.3f);
            yield return new WaitForSeconds(Duration);
            yield return shrinkAnimation.Play(.3f);
            gameObject.SetActive(false);
        }
    }
}