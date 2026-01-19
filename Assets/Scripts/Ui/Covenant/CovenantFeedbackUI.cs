using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace GenshinImpactMovementSystem
{
    public class CovenantFeedbackUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private float displayTime = 2f;

        private Coroutine currentRoutine;

        public void Show(string message)
        {
            if(currentRoutine != null)
            {
                StopCoroutine(currentRoutine);
            }

            currentRoutine = StartCoroutine(ShowRoutine(message));
        }

        private IEnumerator ShowRoutine(string message)
        {
            text.text = message;
            text.gameObject.SetActive(true);

            yield return new WaitForSeconds(displayTime);

            text.gameObject.SetActive(false);
        }
    }
}
