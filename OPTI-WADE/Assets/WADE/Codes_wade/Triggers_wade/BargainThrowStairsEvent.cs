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
using WADE.Codes_wade.Character_wade;
using WADE.Codes_wade.Gameplay_wade;
using WADE.Codes_wade.InputMrg_wade;
using WADE.Codes_wade.SoundSystem_wade;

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
      public GameObject handWavesLeft;
      public GameObject handWavesRight;

      public GameObject destination;
      
      private GameObject hand0;
      private GameObject hand1;
      private Animator handPlatform0Animator;
      private Animator handPlatform1Animator;
      
      private SwipeMoveInput _swipe;
      private WADECharacterController _player;
      private WADEGameMain _gameMain;
      
      public GameStageType BindedGameStageType;
      public Predicate<BaseGameStage> IsStageClear;
      private bool notAdded = true;

      private void Start()
      {
          hand0 = handsGroup.transform.Find("Hand0").gameObject;
          hand1 = handsGroup.transform.Find("Hand1").gameObject;
          handPlatform0Animator = hand0.transform.Find("HandPlatform0").GetComponent<Animator>();
          handPlatform1Animator = hand1.transform.Find("HandPlatform1").GetComponent<Animator>();
          
          //find the swipe controller
          _swipe = WADEGameMain.Instance.GetComponent<SwipeMoveInput>();
          _gameMain = WADEGameMain.Instance;
          // bind events
          InitializeEvent();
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
              
              WADECharacterController.Instance.Mover.MoveToInX(destination.transform.position);
              
              handWavesLeft.SetActive(true);
              handWavesRight.SetActive(true);
              
          });//only used to delay the animator
          handsGroup.transform.DOMoveY(-0.2f, 3f).SetEase(Ease.OutBack).SetDelay(5.5f).OnComplete(() =>
          {
              bargainStageCamera.gameObject.SetActive(false);
              //WADECharacterController.Instance.transform.parent = hand0.transform;
              WADECharacterController.Instance.GetComponent<OnHandCharacter>().EnableSyncWithHand();
              VirtualCamCtrl.Instance.ChangeToHandCamera();
          });
          
          // first set not moving
          if (_player == null)
          {
              _player = WADEGameMain.Instance.WadeCharacterController;
          }

          _player.Mover.DisableMovement();
          AddSwipeEvents();
          
      }
      

      
      
      #region Events

      private void OnSwipeREvent(Vector2 deltaScreen)
      {
          _player.Mover.MoveForwardFailed();
          print(1000);
      } 
        
      private void OnSwipeLEvent(Vector2 deltaScreen)
      {
          _player.Mover.MoveBackwardFailed();
      }


      #endregion

      #region Handle Events

      private void AddSwipeEvents()
      {
          if (notAdded)
          {
              _swipe.SwipeRightEvent.AddListener(OnSwipeREvent);
              _swipe.SwipeLeftEvent.AddListener(OnSwipeLEvent);
              notAdded = false;
          }
      }


      /// <summary>
      ///  check clear if the stage is cleared
      /// </summary>
      private void InitializeEvent()
      {
          if (BindedGameStageType != GameStageType.NONE)
          {
              IsStageClear = stage => stage.IsStageCleared();
          }
      }
        
      #endregion
      
      #region Clean

      private void OnDestroy()
      {
          CleanAllEvents();
      }
      private void OnDisable()
      {
          CleanAllEvents();
      }

      void CleanAllEvents()
      {
          _swipe.SwipeRightEvent.RemoveListener(OnSwipeREvent);
          _swipe.SwipeLeftEvent.RemoveListener(OnSwipeLEvent);
      }

      #endregion

    }
}
