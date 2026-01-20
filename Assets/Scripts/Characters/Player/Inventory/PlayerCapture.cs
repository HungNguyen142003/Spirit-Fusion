using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class PlayerCapture : MonoBehaviour
    {
        [SerializeField] private SpiritInventory inventory;

        private void Start()
        {
            inventory = GetComponent<SpiritInventory>();
        }

        private void OnTriggerStay(Collider other)
        {
            SpiritCapture spiritCapture = other.GetComponent<SpiritCapture>();
            Spirit spirit = other.GetComponent<Spirit>();
            if (spiritCapture == null) return;

            if (!spiritCapture.CanBeCaptured()) return;

            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("vao1");
                inventory.AddSpirit(spirit);
                spiritCapture.Capture();
            }
        }
    }
}
