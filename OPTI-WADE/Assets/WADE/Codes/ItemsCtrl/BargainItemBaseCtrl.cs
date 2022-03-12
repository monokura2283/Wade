using System;
using UnityEngine;
using Random = UnityEngine.Random;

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

        private bool isJumped = false;
        private float jumpCounter = 0;

        public ItemGameState RunningState => itemRunningState;
        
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

            if (itemRunningState == ItemGameState.C_InWater)
            {
                var vel = _rigidbody.velocity;
                vel.x = 1;
                _rigidbody.velocity = vel;
                jumpCounter += Time.fixedDeltaTime;
                if (jumpCounter > 1.5f)
                {
                    // RandomJump();
                    jumpCounter = 0;
                }
            }
        }

        public void OnHandArea()
        {
            itemRunningState = ItemGameState.C_OnHand;
        }

        public void SetSpawnPosition(Vector3 spawnPos)
        {
            
        }

        public void Respawn(Vector3 pos)
        {
            isJumped = false;
            transform.position = pos;
        }

        private void RandomJump()
        {
           var rNum =  Random.Range(1, 10);
           if (rNum <= 5)
           {
               _rigidbody.AddForce(Vector3.up * 50);
               Debug.Log("add up force");
           }
        }
    }
}
