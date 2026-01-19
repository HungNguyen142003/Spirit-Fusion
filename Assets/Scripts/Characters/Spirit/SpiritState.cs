using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class SpiritState : MonoBehaviour
    {
        public enum State
        {
            Wild,
            Captured
        }

        public State currentState = State.Wild;

        public void Capture()
        {
            currentState = State.Captured;
            Debug.Log("Spirit captured");
        }
    }
}
