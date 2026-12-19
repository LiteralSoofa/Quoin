using System;
using UnityEngine;
using Random = UnityEngine.Random;


namespace Utils
{
    public class FloatAnimation : MonoBehaviour
    {
        private const float SPEED = 5f;
        private const float MAX_DEGREES = 7f;
        private float offset;
        private void Awake()
        {
            offset = Random.value / 10f;
        }

        private void Update()
        {
            float z = Mathf.PingPong((Time.time + offset) * SPEED, MAX_DEGREES) - MAX_DEGREES / 2f;
            Vector3 angles = transform.eulerAngles;
            angles.z = z;
            transform.eulerAngles = angles;
        }
    }
}