using System;
using DG.Tweening;
using UnityEngine;
using WADE.Codes.Core;
using WADE.Codes.Gameplay;

namespace WADE.Codes
{
    public class WADECharacterController : MonoBehaviourSingleton<WADECharacterController>
    {
        private Vector3 lastPosition;

        private void Awake()
        {
            lastPosition = transform.position;
        }

        public void ResetLastPosition()
        {
            transform.position = lastPosition;
        } 
        public void UpdateLastPosition()
        {
             lastPosition = transform.position;
        }

        public void RaiseUp()
        {
            transform.DOMove(transform.position - Vector3.up * .2f, 1);
        }

        public float GetDistToOcean()
        {
            return Mathf.Clamp01((transform.position.y - (-0.2f)) / (1.26f - (-0.2f)));
        }
    }
}
