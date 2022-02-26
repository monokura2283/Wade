using System;
using UnityEngine;
using WADE.Codes.Core;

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
    }
}
