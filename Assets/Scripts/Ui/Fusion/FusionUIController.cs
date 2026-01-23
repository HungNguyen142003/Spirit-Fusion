using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class FusionUIController : MonoBehaviour
    {
        [SerializeField] private SpiritInventory inventory;
        [SerializeField] private Weapon weapon;

        public void FuseFirstSpirit()
        {
            if (inventory.ownedSpirits.Count == 0)
            {
                Debug.Log("No spirit to fuse");
                return;
            }

            if (weapon.HasSpirit())
            {
                Debug.Log("Weapon already has a spirit");
                return;
            }

            Spirit spirit = inventory.ownedSpirits[0];
            weapon.AttachSpirit(spirit);

            Debug.Log("Fusion successful");
        }
    }
}
