using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class SpiritCapture : MonoBehaviour
    {
        [SerializeField] private SpiritHealth health;
        [SerializeField] private SpiritState state;

        private void Awake()
        {
            health = GetComponent<SpiritHealth>();
            state = GetComponent<SpiritState>();
        }

        public bool CanBeCaptured()
        {
            return health.IsDefeated && state.currentState == SpiritState.State.Wild;
        }

        public void Capture()
        {
            if (!CanBeCaptured()) return;

            state.Capture();
            gameObject.SetActive(false);
        }
    }
}
