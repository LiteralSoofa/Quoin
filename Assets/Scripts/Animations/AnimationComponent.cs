using System.Collections;
using UnityEngine;

namespace Animations
{
    public abstract class AnimationComponent : MonoBehaviour
    {
        public void Play(float duration)
        {
            StartCoroutine(Animation_Implementation(duration));
        }

        protected abstract IEnumerator Animation_Implementation(float duration);
    }
}