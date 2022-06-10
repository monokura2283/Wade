using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.CameraMrg;
using WADE.Codes.Character;
using WADE.Codes.SoundSystem;
using WADE.Codes.Triggers.WallTriggers;
using WADE.Codes_wade.Character_wade;
using WADE.Codes_wade.ItemsCtrl_wade;
using WADE.Codes_wade.ItemsCtrl_wade.New_Bubble_wade;
using WADE.Codes_wade.SoundSystem_wade;
using WADE.Codes_wade.Triggers_wade.WallTriggers_wade;

namespace WADE.Codes.Triggers
{
    public class BubbleDisappearEvent : MonoBehaviour
    {
        public GameObject depressionGroup;
        public GameObject topSoftWall;
        public GameObject topHardWall;
        public GameObject leftSoftWallForCharacter;
        public GameObject fishingNet;
        public GameObject backFog;
        public TrapStopTrigger trapStopTrigger;
        [SerializeField]private SoundEventAsset clearSoundEvent;


        private bool isTriggered = false;
        private void OnTriggerEnter(Collider other)
        {
            
            if (!isTriggered && other.transform.GetComponent<CharacterMove>() != null)
            {
                isTriggered = true;
                backFog.SetActive(false);
                //fishingNet broken
                fishingNet.GetComponent<FishingNetCtrl>().Disappear();
                //bubble disappear
                topSoftWall.SetActive(false);
                topHardWall.SetActive(false);
                leftSoftWallForCharacter.SetActive(false);
                //resume player
                trapStopTrigger.ResumePlayer();
                WADECharacterController.Instance.GetComponent<Collider>().isTrigger = true;
                WADECharacterController.Instance.GetComponent<BubbleCharacter>().enabled = false;
                //change camera back
                VirtualCamCtrl.Instance.ChangeToRightOffsetCamera();
                //sfx
                SoundManager.PlayAudio(clearSoundEvent);
            }
            
        }
    }
}