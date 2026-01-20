using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class SpiritCapture : MonoBehaviour
    {
        [SerializeField] private SpiritHealth health;
        [SerializeField] private Spirit spirit;

        private void Awake()
        {
            health = GetComponent<SpiritHealth>();
            spirit = GetComponent<Spirit>();
        }

        public bool CanBeCaptured()
        {
            return health.IsDefeated && spirit.Data.state == SpiritState.Wild;
        }

        public void Capture()
        {
            if (!CanBeCaptured()) return;
            spirit.Data.state = SpiritState.Captured;
            gameObject.SetActive(false);
        }
    }
}
