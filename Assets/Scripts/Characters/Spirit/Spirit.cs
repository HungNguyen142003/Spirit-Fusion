using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class Spirit : MonoBehaviour
    {
        [field: Header("References")]
        [field: SerializeField] public SpiritData Data { get; private set; }
    }
}
