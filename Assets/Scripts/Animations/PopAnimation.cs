using System.Collections;
using UnityEngine;

namespace Animations
{
    public class PopAnimation : AnimationComponent
    {
        protected override IEnumerator Animation_Implementation(float duration)
        {
            transform.localScale = Vector3.zero;

            float elapsed = 0;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                
                float t = Mathf.SmoothStep(0, 1, elapsed / duration);
                transform.localScale = Vector3.one * t;
                
                yield return null;
            }
        }
    }
}