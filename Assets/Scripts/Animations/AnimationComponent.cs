using System.Collections;
using UnityEngine;

namespace Animations
{
    public abstract class AnimationComponent : MonoBehaviour
    {
        public Coroutine Play(float duration)
        {
            return StartCoroutine(Animation_Implementation(duration));
        }
        
        protected abstract IEnumerator Animation_Implementation(float duration);
    }
}