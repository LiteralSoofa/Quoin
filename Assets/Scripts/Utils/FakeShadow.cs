using System;
using UnityEngine;

namespace Utils
{
    public class FakeShadow : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private void Awake()
        {
            spriteRenderer = GetComponentInParent<SpriteRenderer>();
            
            if (!spriteRenderer)
            { 
                enabled = false;
                return;
            }
            
            
        }
    }
}