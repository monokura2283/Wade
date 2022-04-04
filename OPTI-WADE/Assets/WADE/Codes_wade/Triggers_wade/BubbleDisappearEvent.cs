using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.Triggers.WallTriggers;
using WADE.Codes_wade.ItemsCtrl_wade.New_Bubble_wade;

namespace WADE.Codes.Triggers
{
    public class BubbleDisappearEvent : MonoBehaviour
    {
        public GameObject depressionGroup;
        public GameObject fishingNet;
        public TrapStopTrigger trapStopTrigger;


        private bool isTriggered = false;
        private void OnTriggerEnter(Collider other)
        {
            if (!isTriggered)
            {
                isTriggered = true;
                //fishingNet broken
                fishingNet.SetActive(false);
                //bubble disappear
                depressionGroup.SetActive(false);
                //resume player
                trapStopTrigger.ResumePlayer();
                WADECharacterController.Instance.GetComponent<Collider>().isTrigger = true;
                WADECharacterController.Instance.GetComponent<BubbleCharacter>().enabled = false;
            }
            
        }
    }
}