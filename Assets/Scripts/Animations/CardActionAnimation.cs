using System.Collections;
using UnityEngine;

namespace Animations
{
    public class CardActionAnimation : AnimationComponent
    {
        private Vector3 originalScale;

        [SerializeField] private int numberOfHalfCycles = 5;
        [SerializeField] private float maxDegrees = 20;
        
        protected override IEnumerator Animation_Implementation()
        {
            yield return Phase1(1 * duration / 4);
            yield return Phase2(2 * duration / 4);
            yield return Phase3(1 * duration / 4);
        }


        private IEnumerator Phase1(float phaseDuration)
        {
            originalScale = transform.localScale;
            float elapsed = 0;
            
            while (elapsed < phaseDuration)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.SmoothStep(0, 1, elapsed / phaseDuration);
                transform.localScale = originalScale + Vector3.one * (.15f * t);

                yield return null;
            }
        }

        private IEnumerator Phase2(float phaseDuration)
        {
            float elapsed = 0;
            
            while (elapsed < phaseDuration)
            {
                elapsed += Time.deltaTime;
                
                float t = Mathf.SmoothStep(0, 1, elapsed / phaseDuration);
                float z = maxDegrees * Mathf.Sin(Mathf.PI * t * numberOfHalfCycles);
                
                Vector3 angles = transform.eulerAngles;
                angles.z = z;
                transform.eulerAngles = angles;
                
                yield return null;
            }
        }

        private IEnumerator Phase3(float phaseDuration)
        {
            float elapsed = 0;
            
            while (elapsed < phaseDuration)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.SmoothStep(1, 0, elapsed / phaseDuration);
                transform.localScale = originalScale + Vector3.one * (.15f * t);

                yield return null;
            }
        }
    }
}