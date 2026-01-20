using UnityEngine;

namespace GenshinImpactMovementSystem
{
    using UnityEngine;

    public class PlayerAttackTrigger : MonoBehaviour
    {
        [SerializeField] private CovenantController covenantController;
        public int damage = 1;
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

            spirit.TakeDamage(damage);
            covenantController.covenantUsedCorrectly = true;
            attackThisFrame = false;
        }
    }
}
