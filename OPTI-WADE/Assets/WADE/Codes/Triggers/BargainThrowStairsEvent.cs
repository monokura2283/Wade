using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using WADE.Codes.ItemsCtrl;
using DG.Tweening;

namespace WADE.Codes.Triggers
{
    public class BargainThrowStairsEvent : WadeTriggerEvent
    {
      

      public CinemachineVirtualCamera bargainStageCamera;
      public Animator throwStairsAnimator;
      public GameObject handsGroup;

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
          handsGroup.transform.DOMoveY(-0.2f, 3f).SetEase(Ease.OutBack).SetDelay(5.5f).OnComplete(() =>
          {
              bargainStageCamera.gameObject.SetActive(false);
              //todo: resume interaction
          });

      }

    }
}
