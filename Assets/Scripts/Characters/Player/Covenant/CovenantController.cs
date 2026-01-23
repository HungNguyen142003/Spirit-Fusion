using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    using System;
    using UnityEngine;

    public class CovenantController : MonoBehaviour
    {
        [SerializeField] public Spirit activeSpirit;

        [SerializeField] private PlayerModeController modeController;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private SpiritInventory inventory;

        [SerializeField] private float misuseTimeLimit = 3f;
        private float covenantTimer;
        public bool covenantUsedCorrectly;

        private void Awake()
        {
            modeController = GetComponent<PlayerModeController>();
            stats = GetComponent<PlayerStats>();
            inventory = GetComponent<SpiritInventory>();
        }
        private void Update()
        {
            if (activeSpirit == null) return;

            covenantTimer += Time.deltaTime;

            if (!covenantUsedCorrectly && covenantTimer >= misuseTimeLimit)
            {
                SpiritDisapproves(activeSpirit);
            }
        }

        public void ActivateCovenant(Spirit spirit)
        {
            if (activeSpirit != null) return;

            if (spirit.Data.trust < 30)
            {
                Debug.Log("Spirit does not trust you enough");
                return;
            }

            activeSpirit = spirit;
            covenantTimer = 0f;
            covenantUsedCorrectly = false;

            modeController.EnterCovenant();
            stats.ApplyCovenantBuff();

            spirit.Data.ChangeTrust(10);

            Debug.Log("Covenant activated with " + spirit.Data.spiritName);
        }

        private void SpiritDisapproves(Spirit spirit)
        {
            spirit.Data.ChangeTrust(-10);
            //CheckSpiritDeparture(spirit);

            Debug.Log("Spirit disapproves");
            Debug.Log("Trust now: " + spirit.Data.trust);
        }

        public void DeactivateCovenant()
        {
            Debug.Log("Covenant ended");

            stats.RemoveCovenantBuff();
            activeSpirit = null;
            modeController.ExitCovenant();
        }

        private void CheckSpiritDeparture(Spirit spirit)
        {
            if (spirit.Data.trust > 0) return;

            spirit.Data.state = SpiritState.Departed;

            modeController.ExitCovenant();

            inventory.RemoveSpirit(spirit);
            activeSpirit = null;

            Debug.Log($"{spirit.Data.spiritName} has departed.");
        }
    }

}
