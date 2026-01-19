using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    using UnityEngine;

    public class CovenantController : MonoBehaviour
    {
        [SerializeField] public Spirit activeSpirit;

        [SerializeField] private PlayerModeController modeController;
        [SerializeField] private PlayerStats stats;

        private void Awake()
        {
            modeController = GetComponent<PlayerModeController>();
            stats = GetComponent<PlayerStats>();
        }

        public void ActivateCovenant(Spirit spirit)
        {
            SpiritData spiritData = spirit.Data;
            if (spiritData.trust < 30)
            {
                Debug.Log("Spirit does not trust you enough");
                return;
            }

            activeSpirit = spirit;
            modeController.EnterCovenant();
            stats.ApplyCovenantBuff();

            Debug.Log("Covenant activated with " + spiritData.spiritName);
        }

        public void DeactivateCovenant()
        {
            Debug.Log("Covenant ended");

            stats.RemoveCovenantBuff();
            activeSpirit = null;
            modeController.ExitCovenant();
        }
    }

}
