using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class PlayerModeController : MonoBehaviour
    {
        [SerializeField] public PlayerMode currentMode = PlayerMode.Normal;

        public void EnterCovenant()
        {
            currentMode = PlayerMode.Covenant;
            Debug.Log("Enter Covenant Mode");
        }

        public void ExitCovenant()
        {
            currentMode = PlayerMode.Normal;
            Debug.Log("Exit Covenant Mode");
        }

        public bool IsInCovenant()
        {
            return currentMode == PlayerMode.Covenant;
        }
    }

}
