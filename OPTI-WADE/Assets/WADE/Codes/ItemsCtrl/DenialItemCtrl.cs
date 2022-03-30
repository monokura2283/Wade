using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace WADE.Codes.ItemsCtrl
{
    public class DenialItemCtrl : MonoBehaviour
    {
        [Header("死亡区域 Y 值")]
        public float clearY = -0.55f;

        [Header("max angular velocity")][SerializeField]
        private float maxAngularVelocity = 2;
        
        [Header("running state")]
        public ItemGameState itemGameState = ItemGameState.Normal;

        [Header("消除等待时间（秒）")] private float cleanWaitTime = 2;

        private Floater.Floater _floater;
        private Rigidbody _rigidbody;
        private Vector3 _backDestination;

        private float deadCounter = 0;

        public bool waitToClean => itemGameState == ItemGameState.Dead;
        
        private void Start()
        {
             _rigidbody = GetComponent<Rigidbody>();
             _rigidbody.maxAngularVelocity = 2;
             _floater = GetComponent<Floater.Floater>();
        }

        private void Update()
        {
           CheckDeadZone();
        }
        
        public void ThrowBack(Vector3 backPosition)
        {
            itemGameState = ItemGameState.Return;
            _floater.enabled = false;
            _rigidbody.velocity = Vector3.zero;
            var revertDir = (backPosition - transform.position).normalized;
            _rigidbody.velocity = revertDir;
            _backDestination = backPosition;
        }

        private void FixedUpdate()
        {
           UpdateBackMoving();
           UpdateCleaningObject();
        }



        public void SetDragging()
        {
            itemGameState = ItemGameState.Dragging;
            _floater.enabled = false;
        }

        public void LoseDragging()
        {
            if (itemGameState != ItemGameState.Dead)
            {
                itemGameState = ItemGameState.Normal;
                _floater.enabled = true;
            }
        }
        
        
        private void UpdateBackMoving()
        {
            float factor = 1;
            if (itemGameState == ItemGameState.Return)
            {
                var dist =  Vector2.Distance(_backDestination, transform.position);
                if (dist < .8)
                {
                    factor = dist;
                }
                
                if (dist < 0.3)
                {
                    factor = 0;
                    itemGameState = ItemGameState.Normal;
                }
               
                _rigidbody.velocity = (_backDestination - transform.position).normalized * factor ;
            }
        }


        void CheckDeadZone()
        {
            var cleared = itemGameState == ItemGameState.Dead;
            if (!cleared && transform.position.y < clearY)
            {
                itemGameState = ItemGameState.Dead;
                GetComponent<Floater.Floater>().enabled = false;
            }

            if (transform.position.y > clearY)
            {
                itemGameState = ItemGameState.Normal;
                GetComponent<Floater.Floater>().enabled = true;
                deadCounter = 0;
            }
        }

        /// <summary>
        ///  count if the object goes into a dead zone. reset the timer once it goes out of the water plane 
        /// </summary>
        private void UpdateCleaningObject()
        {
            if (itemGameState == ItemGameState.Dead)
            {
                deadCounter += Time.fixedDeltaTime;
                if (deadCounter >= cleanWaitTime)
                {
                    CleanSelf();
                }
            }
        }
        
        void CleanSelf()
        {
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            var spawn = DenialSpawn.Instance;
            spawn.RemoveItem(this);
        }
    }
}
