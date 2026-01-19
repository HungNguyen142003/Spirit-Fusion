using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class PlayerCommandReceiver : MonoBehaviour
    {
        [SerializeField] private CovenantController covenantController;
        [SerializeField] private SpiritInventory inventory;

        private void Awake()
        {
            covenantController = GetComponent<CovenantController>();
            inventory = GetComponent<SpiritInventory>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                if (inventory.ownedSpirits.Count > 0)
                {
                    covenantController.ActivateCovenant(
                        inventory.ownedSpirits[0]
                    );
                }
            }

            if (Input.GetKeyDown(KeyCode.V))
            {
                covenantController.DeactivateCovenant();
            }
        }
    }

}
