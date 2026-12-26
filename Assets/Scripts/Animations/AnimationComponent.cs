using System.Collections;
using UnityEngine;

namespace Animations
{
    public abstract class AnimationComponent : MonoBehaviour
    {
        [SerializeField] protected float duration = 1f;
        
        public Coroutine Play()
        {
            return StartCoroutine(Animation_Implementation());
        }
        
        protected abstract IEnumerator Animation_Implementation();
    }
}