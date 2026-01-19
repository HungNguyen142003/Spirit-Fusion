using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class SpiritHealth : MonoBehaviour
    {
        public int maxHP;
        private int currentHP;
        private Spirit spirit;

        public bool IsDefeated => currentHP <= 0;
        private void Awake()
        {
            spirit = GetComponent<Spirit>();
        }
        void Start()
        {
            maxHP = spirit.Data.maxHP;
            currentHP = maxHP;
        }

        public void TakeDamage(int damage)
        {
            if (IsDefeated) return;

            currentHP -= damage;
            Debug.Log("Spirit HP: " + currentHP);

            if (currentHP <= 0)
            {
                OnDefeated();
            }
        }

        void OnDefeated()
        {
            Debug.Log("Spirit weakened - ready to capture");
        }
    }

}
