using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace WADE.Codes.ItemsCtrl
{
    
    /// <summary>
    ///  fish item controller
    /// </summary>
    public class BargainItemBaseCtrl : MonoBehaviour
    {
        #region parameters
        [Header("运行时状态")]
        [SerializeField] private ItemGameState itemRunningState = ItemGameState.C_InWater;
        [Header("Mass Value")] public float massValue = 7;
        [Header("出水高度")] public float outWaterHeight = -1.26f;
        #endregion

        #region component
        private Rigidbody _rigidbody;
        public Collider _collider;
        private Vector3 spawnPosition;
        #endregion

        #region variables
        private float fallingTime = 0;
        private bool isJumped = false;
        private float jumpCounter = 0;
        private float outWaterCounter = 0;
        #endregion
       
        public ItemGameState RunningState => itemRunningState;
        
        private void Start()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<CapsuleCollider>();
        }

        /// <summary>
        ///  wake up and move
        /// </summary>
        /// <param name="weight"></param>
        public void WakeUp(int weight = -1)
        {
            massValue = weight <= 0 ? massValue : weight;
            transform.name = $"fish_{massValue}";
            _collider.isTrigger = true;
            
            gameObject.SetActive(true);
        }

        public void SetDragging()
        {
            fallingTime = 0;
            _collider.isTrigger = true;
            _rigidbody.velocity = Vector3.zero;
            itemRunningState = ItemGameState.C_Drag;
        }
        
        
        public void LoseDragging()
        {
            FallOff();
        }

        void FallOff()
        {
            _collider.isTrigger = false;
            _rigidbody.velocity = Vector3.zero;
            itemRunningState = ItemGameState.C_Falling;
            fallingTime = 0;
        }


        private void FixedUpdate()
        {
            if (itemRunningState == ItemGameState.C_Falling)
            {
                fallingTime += Time.fixedTime;
                _rigidbody.AddForce(Physics.gravity*0.1f);
            }

            if (itemRunningState == ItemGameState.C_InWater )
            {
                var vel = _rigidbody.velocity;
                vel.x = 1;
                _rigidbody.velocity = vel;
                if (!isJumped)
                {
                    jumpCounter += Time.fixedDeltaTime;
                    if (jumpCounter > 1.5f)
                    {
                        // RandomJump();
                        jumpCounter = 0;
                    }
                }
                // add vel in up Y
                if (transform.position.y >= outWaterHeight)
                {
                    vel = _rigidbody.velocity;
                    vel.y += 9.8f * Time.fixedDeltaTime;
                }
                // back to water , disable the y velocity
                if (isJumped && transform.position.y <= spawnPosition.y)
                {
                    vel = _rigidbody.velocity;
                    vel.y = 0;
                    _rigidbody.velocity = vel;
                }
            }
        }

        public void OnHandArea()
        {
            itemRunningState = ItemGameState.C_OnHand;
        }

        public void SetSpawnPosition(Vector3 spawnPos)
        {
            spawnPosition = spawnPos;
        }

        public void Respawn()
        {
            isJumped = false;
            itemRunningState = ItemGameState.C_InWater;
            _rigidbody.velocity = Vector3.zero;
            transform.position = spawnPosition;
        }

        #region useless codes

        private void RandomJump()
        {
            if (isJumped)
            {
                return;
            }
            
            var rNum =  Random.Range(1, 10);
            if (rNum <= 5)
            {
                _rigidbody.AddForce(Vector3.up * 10);
                isJumped = true;
            }
        }

        #endregion
     
    }
}
