using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using WADE.Codes.ItemsCtrl;
using DG.Tweening;
using WADE.Codes.SoundSystem;

namespace WADE.Codes.Triggers
{
    public class BargainThrowStairsEvent : WadeTriggerEvent
    {
      

      public CinemachineVirtualCamera bargainStageCamera;
      public Animator throwStairsAnimator;
      public GameObject handsGroup;

      public SoundEventAsset outWaterAndThrowStairsSoundEvent;
      public SoundEventAsset outWaterSoundEvent;

      public ParticleSystem waterSplashHandOutParticles;
      public ParticleSystem waterSplashHandInParticles;
      public ParticleSystem waterSplashHandLeftParticles;
      public ParticleSystem waterSplashHandRightParticles;
      
      private GameObject hand0;
      private GameObject hand1;
      private Animator handPlatform0Animator;
      private Animator handPlatform1Animator;
      
      

      private void Start()
      {
          hand0 = handsGroup.transform.Find("Hand0").gameObject;
          hand1 = handsGroup.transform.Find("Hand1").gameObject;
          handPlatform0Animator = hand0.transform.Find("HandPlatform0").GetComponent<Animator>();
          handPlatform1Animator = hand1.transform.Find("HandPlatform1").GetComponent<Animator>();
      }

      /*建议业务逻辑单拆一个类 */
      public override void WaveAction()
      {
          //spawn
          base.WaveAction();
          //change camera
          bargainStageCamera.gameObject.SetActive(true);
          //todo: pause interaction
          //animation
          throwStairsAnimator.SetTrigger("Start");
          
          //sfx
          SoundManager.PlayAudio(outWaterAndThrowStairsSoundEvent);
          
          //vfx
          waterSplashHandOutParticles.Play();
          waterSplashHandInParticles.Play();


          handsGroup.transform.DOScale(handsGroup.transform.localScale, 5.5f).OnComplete(() =>
          {
              handPlatform0Animator.SetTrigger("Start");
              handPlatform1Animator.SetTrigger("Start");
              //sfx
              SoundManager.PlayAudio(outWaterSoundEvent);
              //vfx
              waterSplashHandLeftParticles.Play();
              waterSplashHandRightParticles.Play();
              
          });//only used to delay the animator
          handsGroup.transform.DOMoveY(-0.2f, 3f).SetEase(Ease.OutBack).SetDelay(5.5f).OnComplete(() =>
          {
              bargainStageCamera.gameObject.SetActive(false);
              //todo: resume interaction
          });

      }


    }
}
