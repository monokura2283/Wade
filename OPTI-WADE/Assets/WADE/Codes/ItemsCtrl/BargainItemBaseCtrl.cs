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


        private void Start()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        public void SetDragging()
        {
            GetComponent<Collider>().isTrigger = true;
            fallingTime = 0;
            _rigidbody.velocity = Vector3.zero;
            itemRunningState = ItemGameState.C_Drag;
        }
        
        
        public void LoseDragging()
        {
            FallOff();
        }


        void FallOff()
        {
            GetComponent<Collider>().isTrigger = false;
            _rigidbody.velocity = Vector3.zero;
            itemRunningState = ItemGameState.C_Falling;
            fallingTime = 0;
        }


        private void FixedUpdate()
        {
            if (itemRunningState == ItemGameState.C_Falling)
            {
                fallingTime += Time.fixedTime;
                var vel = _rigidbody.velocity;
                vel.y = 1f;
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
