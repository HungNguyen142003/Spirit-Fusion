using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class Weapon : MonoBehaviour
    {
        public Spirit currentSpirit;
        [SerializeField] private PlayerStats playerStats;
        [Header("Skill Effect")]
        [SerializeField] private ParticleSystem skillEffect;
        public void AttachSpirit(Spirit spirit)
        {
            currentSpirit = spirit;
            spirit.Data.state = SpiritState.Fused;
            //APPLY WEAPON BUFF
            playerStats.ApplyWeaponFusionBuff();

            Debug.Log("Spirit " + spirit.Data.spiritName + " fused to weapon");
        }

        public void DetachSpirit()
        {
            if (currentSpirit == null) return;

            playerStats.RemoveWeaponFusionBuff();
            currentSpirit = null;

            Debug.Log("Spirit removed from weapon");
        }

        public bool HasSpirit()
        {
            return currentSpirit != null;
        }

        // ===== DAY 12 SKILL =====
        public void UseSpiritSkill()
        {
            if (!HasSpirit())
            {
                Debug.Log("No Spirit – cannot use skill");
                return;
            }

            // PLAY PARTICLE
            skillEffect.Play();

            Debug.Log("Spirit Skill Activated: Spirit Slash");
        }
    }

}
