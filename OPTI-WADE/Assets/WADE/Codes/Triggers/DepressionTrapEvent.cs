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
using WADE.Codes.SoundSystem;

namespace WADE.Codes.Triggers
{
    public class DepressionTrapEvent : WadeTriggerEvent
    {
        public GameObject fishingNet;
          
          

        public override void WaveAction()
        {
            //trap animation
            fishingNet.transform.DOMoveY(0.5f, 1.5f).SetDelay(2f).SetEase(Ease.InOutQuad);
            //set collision
            CapsuleCollider[] capsuleColliders = new CapsuleCollider[1];
            capsuleColliders[0] = WADECharacterController.Instance.Mover.transform.GetComponent<CapsuleCollider>();
            fishingNet.transform.Find("Net").GetComponent<Cloth>().capsuleColliders = capsuleColliders;
            
             //change camera
            VirtualCamCtrl.Instance.ChangeToCenterCamera();


        }


    }
}
