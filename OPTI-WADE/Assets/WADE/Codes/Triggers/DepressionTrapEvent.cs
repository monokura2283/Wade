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
            

            
             //change camera
            VirtualCamCtrl.Instance.ChangeToCenterCamera();

            //fishing net
            fishingNet.GetComponent<FishingNetCtrl>().TrackCharacter();
        }


    }
}
