using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class WeaponSkillController : MonoBehaviour
    {
        [SerializeField] private Weapon weapon;

        private void Awake()
        {
            weapon = GetComponent<Weapon>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                weapon.UseSpiritSkill();
            }
        }
    }

}
