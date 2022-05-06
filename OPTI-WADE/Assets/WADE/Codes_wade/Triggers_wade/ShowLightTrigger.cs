using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;

namespace WADE.Codes.Triggers.WallTriggers
{
    public class ShowLightTrigger : MonoBehaviour
    {
        private WADECharacterController _player;
        public GameObject headLight;
        private bool isTriggered = false;
        private void OnTriggerEnter(Collider other)
        {
            if (isTriggered) return;
            if (null == other.GetComponent<WADECharacterController>())
            {
                return;
            }
            
            if(_player == null) _player =other.GetComponent<WADECharacterController>();
            headLight.SetActive(true);
            isTriggered = true;
        }
    }
}


