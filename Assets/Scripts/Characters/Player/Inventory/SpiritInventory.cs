using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class SpiritInventory : MonoBehaviour
    {
        public List<Spirit> ownedSpirits = new List<Spirit>();
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.I))
            {
                DebugInventory();
            }
        }

        void DebugInventory()
        {
            Debug.Log("=== Spirit Inventory ===");
            foreach (var spirit in ownedSpirits)
            {
                Debug.Log(spirit.Data.spiritName);
            }
        }

        public void AddSpirit(Spirit spirit)
        {
            if (spirit.Data.state == SpiritState.Departed) return;

            ownedSpirits.Add(spirit);
        }

        public void RemoveSpirit(Spirit spirit)
        {
            if (!ownedSpirits.Contains(spirit))
                return;

            ownedSpirits.Remove(spirit);

            Debug.Log("Spirit departed: " + spirit.Data.spiritName);
        }
    }
}
