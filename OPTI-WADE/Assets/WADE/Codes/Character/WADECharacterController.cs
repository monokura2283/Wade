using DG.Tweening;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.Character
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
        
    }
}
