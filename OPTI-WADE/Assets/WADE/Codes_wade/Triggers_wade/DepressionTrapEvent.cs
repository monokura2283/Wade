using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using WADE.Codes.ItemsCtrl;
using DG.Tweening;
using WADE.Codes.CameraMrg;
using WADE.Codes.Character;
using WADE.Codes.Gameplay;
using WADE.Codes.InputMrg;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.ItemsCtrl_wade;
using WADE.Codes_wade.ItemsCtrl_wade.New_Bubble_wade;

namespace WADE.Codes.Triggers
{
    public class DepressionTrapEvent : WadeTriggerEvent
    {
        public GameObject fishingNet;
        public GameObject depressionGroup;
        
        
        [SerializeField] private bool moveInXY = false;
        [SerializeField] private Transform destination;
        [SerializeField] private float speed = -1;
        
        public override void WaveAction()
        {
            base.WaveAction();
            //move to dest
            MoveToDestination();
             //change camera
            VirtualCamCtrl.Instance.ChangeToCenterCamera();
            //fishing net
            fishingNet.GetComponent<FishingNetCtrl>().TrackCharacter();
            //enable character collider
            WADECharacterController.Instance.GetComponent<CapsuleCollider>().isTrigger = false;
            //Only used for delayed actions
            transform.DOScale(transform.localScale, 3f).OnComplete(() =>
            {
                //enable bubble group
                depressionGroup.SetActive(true);
                //enable BubbleCharacter
                WADECharacterController.Instance.GetComponent<BubbleCharacter>().enabled = true;
            });
        }


        
        
        private void MoveToDestination()
        {
            var character = WADECharacterController.Instance;
            
            if (character != null)
            {
                if (!moveInXY)
                {
                    character.Mover.MoveToInX(destination.position, speed);
                }
                else
                {
                    character.Mover.MoveToInXY(destination.position, speed);
                }
            }
        }
        
        

        

    }
}
