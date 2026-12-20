using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Utils;

namespace UI
{
    public class PhysicalButton : MonoBehaviour, IInteractable
    {
        [SerializeField] public bool isActive = true;
        [SerializeField] public UnityEvent onPressed;
        
        public void Interact()
        {
            if (!isActive) return;
            onPressed?.Invoke();
            StartCoroutine(PressAnimation());
        }

        private IEnumerator PressAnimation()
        {
            float duration = 0.1f;
            float elapsed = 0;
            Vector3 origPos = transform.position;
            
            transform.position += Vector3.down * .1f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            transform.position = origPos;
        }

        public void SetActive(bool active)
        {
            isActive = active;
        }
    }
}