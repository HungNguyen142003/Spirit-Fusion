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
            ownedSpirits.Add(spirit);
            Debug.Log("Captured: " + spirit.Data.spiritName);
        }
    }
}
