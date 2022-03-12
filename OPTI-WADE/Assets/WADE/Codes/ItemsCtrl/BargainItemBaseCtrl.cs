using System;
using UnityEngine;

namespace WADE.Codes.ItemsCtrl
{
    public class BargainItemBaseCtrl : MonoBehaviour
    {
        [Header("运行时状态")]
        [SerializeField] private ItemGameState itemRunningState = ItemGameState.C_InWater;

        [Header("Mass Value")] public float massValue = 7;
        
        private Rigidbody _rigidbody;
        private Vector3 spawnPosition;
        private float fallingTime = 0;
        
        public void SetDragging()
        {
            _rigidbody.velocity = Vector3.zero;
            itemRunningState = ItemGameState.C_Drag;
        }
        
        
        public void LoseDragging()
        {
            FallOff();
        }


        void FallOff()
        {
            itemRunningState = ItemGameState.C_Falling;
        }


        private void FixedUpdate()
        {
            if (itemRunningState == ItemGameState.C_Falling)
            {
                var vel = _rigidbody.velocity;
                vel.y = -0.5f * 9.8f * fallingTime * fallingTime;
                _rigidbody.velocity = vel;
            }
        }

        public void OnHandArea()
        {
            itemRunningState = ItemGameState.C_OnHand;
        }

        public void SetSpawnPosition(Vector3 spawnPos)
        {
            
        }
    }
}
