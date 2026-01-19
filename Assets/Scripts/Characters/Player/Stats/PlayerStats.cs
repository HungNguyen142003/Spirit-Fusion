using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class PlayerStats : MonoBehaviour
    {
        public int attack = 1;
        [SerializeField] private CovenantFeedbackUI feedbackUI;
        public void ApplyCovenantBuff()
        {
            attack += 1;
            Debug.Log("Attack buffed");
            feedbackUI.Show("Spirit Empowered!\nAttack +1");
        }

        public void RemoveCovenantBuff()
        {
            attack -= 1;
            Debug.Log("Attack normal");
            feedbackUI.Show("Spirit faded...\nAttack normal");
        }
    }

}
