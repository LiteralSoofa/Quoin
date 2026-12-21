using System.Collections;
using UnityEngine;

namespace Animations
{
    public class ShrinkAnimation : AnimationComponent
    {
        protected override IEnumerator Animation_Implementation(float duration)
        {
            float elapsed = 0;
            Vector3 originalScale = transform.localScale;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                
                float t = Mathf.SmoothStep(1, 0, elapsed / duration);
                transform.localScale = originalScale * t;
                
                yield return null;
            }
        }
    }
}