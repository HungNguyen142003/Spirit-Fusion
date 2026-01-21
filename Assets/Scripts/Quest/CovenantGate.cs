using Unity.VisualScripting;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class CovenantGate : MonoBehaviour
    {
        [SerializeField] private PlayerModeController playerMode;
        private Collider gateCollider;

        private void Awake()
        {
            gateCollider = GetComponent<Collider>();
            gateCollider.isTrigger = false;
        }

        private void Update()
        {
            if (playerMode.IsInCovenant())
            {
                gateCollider.enabled = false;
            }
            else
            {
                gateCollider.enabled = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.gameObject.CompareTag("Player")) return;

            if (!playerMode.IsInCovenant())
            {
                Debug.Log("A Spirit power is required...");
            }
        }
    }
}
