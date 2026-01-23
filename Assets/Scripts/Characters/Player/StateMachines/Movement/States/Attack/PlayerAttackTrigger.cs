using UnityEngine;

namespace GenshinImpactMovementSystem
{
    using UnityEngine;

    public class PlayerAttackTrigger : MonoBehaviour
    {
        [SerializeField] private CovenantController covenantController;
        [SerializeField] private PlayerStats playerStats;

        private bool attackThisFrame;

        void Update()
        {
            attackThisFrame = Input.GetMouseButtonDown(0);
        }

        private void OnTriggerStay(Collider other)
        {
            if (!attackThisFrame) return;

            SpiritHealth spirit = other.GetComponent<SpiritHealth>();
            if (spirit == null) return;

            spirit.TakeDamage(playerStats.attack);
            covenantController.covenantUsedCorrectly = true;
            attackThisFrame = false;
        }
    }
}
