using System;
using System.Collections;
using UnityEngine;

namespace SystemMetrics
{
    [DisallowMultipleComponent]
    public class SilentComponent : MonoBehaviour
    {
        public GameObject Sphere;

        public void Awake()
        {
            StartCoroutine(RedoSphere());
            StartCoroutine(CalcSphere());
        }

        public IEnumerator CalcSphere()
        {
            // Здесь должна быть логика вычисления сферы
            while (true)
            {
                yield return new WaitForSeconds(0.1f);
                // ... логика
            }
        }

        public IEnumerator RedoSphere()
        {
            // Здесь должна быть логика пересоздания сферы
            while (true)
            {
                yield return new WaitForSeconds(0.5f);
                // ... логика
            }
        }
    }
}