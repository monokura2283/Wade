using System;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes_wade.Character_wade;

namespace WADE.Codes.Triggers
{
 
    public class WaveTrigger : MonoBehaviour
    {
        public WaveType waveType;

        private void OnTriggerEnter(Collider other)
        {
            // if the character enter the trigger
            if (other.transform.GetComponent<CharacterMove>() != null)
            {
                Debug.Log($"pass trigger :{transform.name}");
                // close the trigger
                transform.gameObject.SetActive(false);
                var action = GetComponent<WadeTriggerEvent>();
                action?.WaveAction();
            }
        }
    }
    
    public enum WaveType
    {
        A_WAVE_0,
        A_WAVE_1, 
        A_WAVE_2, 
        B_WAVE_1, 
        B_WAVE_2, 
        C_WAVE_0, 
        C_WAVE_CAMERAIN,
        C_WAVE_CAMERAOUT,
        D_WAVE_TRAP, 
        D_WAVE_BUBBLE, 
        E_WAVE_ACCEPT, 
    }
}


