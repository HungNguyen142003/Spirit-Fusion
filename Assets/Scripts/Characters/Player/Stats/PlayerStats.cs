using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class PlayerStats : MonoBehaviour
    {
        public int attack = 1;

        [Header("Fusion Buff")]
        public int fusionAttackBonus = 1;
        private bool fusionBuffApplied;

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

        public void ApplyWeaponFusionBuff()
        {
            if (fusionBuffApplied) return;

            attack += fusionAttackBonus;
            fusionBuffApplied = true;

            feedbackUI.Show("Weapon empowered!\nAttack +" + fusionAttackBonus);
            Debug.Log("Weapon fusion buff applied");
        }

        public void RemoveWeaponFusionBuff()
        {
            if (!fusionBuffApplied) return;

            attack -= fusionAttackBonus;
            fusionBuffApplied = false;

            feedbackUI.Show("Weapon normal");
            Debug.Log("Weapon fusion buff removed");
        }
    }

}
