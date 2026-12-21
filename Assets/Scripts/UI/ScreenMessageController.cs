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

        
        public string Text
        {
            set => messageText.text = value;
        }
        

        public void Show()
        {
            StartCoroutine(Kill(5));
        }

        private IEnumerator Kill(float duration)
        {
            popAnimation.Play(.3f);
            yield return new WaitForSeconds(duration);
            gameObject.SetActive(false);
        }
    }
}