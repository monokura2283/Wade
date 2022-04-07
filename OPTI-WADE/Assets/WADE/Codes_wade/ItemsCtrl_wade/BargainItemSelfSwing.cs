using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class BargainItemSelfSwing : MonoBehaviour
    {
        public GameObject swingPivot;
        public float swingStrenth = 0;
        public float swingMaxTime = 3f;
        
        private bool isSwing = false;
    
  
        private float swingTimeCount = 0;
        private float[] randomPhaseArray = new float[]{0f, 1f/8f, 7f/8f, 1f, 9f/8f, 15f/8f};
        private float randomPhase;
        private void Update()
        {
            if (isSwing)
            {
                
                if (swingTimeCount <= swingMaxTime)
                {
                    swingStrenth = (1 - Mathf.Abs(2 * swingTimeCount - swingMaxTime) / swingMaxTime);//0-1-0
                    Vector3 _rotation = new Vector3(0,0,Mathf.Sin(randomPhase + swingTimeCount * (float)Math.PI) * 20f * swingStrenth);
                    
                    swingPivot.transform.localRotation = Quaternion.Euler(_rotation);
                    //add swing time
                    swingTimeCount += Time.deltaTime;
                }
                else
                {
                    swingPivot.transform.localRotation = Quaternion.identity;
                    isSwing = false;
                }
            }
        
        
        }

        public void StartSwing(float tweenTime)
        {
            isSwing = true;
            swingPivot.transform.DOKill();
            swingTimeCount = 0;
            randomPhase = randomPhaseArray[Random.Range(0, randomPhaseArray.Length)] * Mathf.PI;
            swingMaxTime = tweenTime;
        }

        public void StopSwing(float tweenDuration)
        {
            swingPivot.transform.DOKill();
            swingPivot.transform.DOLocalRotate(Vector3.zero, tweenDuration);
            isSwing = false;
        }
    }
}

