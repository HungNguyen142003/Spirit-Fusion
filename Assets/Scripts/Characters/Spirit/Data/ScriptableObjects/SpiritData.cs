using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    [CreateAssetMenu(fileName = "Spirit", menuName = "Spirit/Spirit Data")]
    public class SpiritData : ScriptableObject
    {
        public string spiritName;
        public int maxHP;

        [Range(0, 100)]
        public int trust = 50;

        public SpiritState state = SpiritState.Wild;

        public void ChangeTrust(int amount)
        {
            trust += amount;
            trust = Mathf.Clamp(trust, 0, 100);
        }
    }
}
