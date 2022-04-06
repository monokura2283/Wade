using System;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Helpers;
using WADE.Codes_wade.Floater_wade;
using WADE.Codes_wade.ItemsCtrl_wade;

namespace WADE.Codes.ItemsCtrl
{
    public class DenialItemCtrl : MonoBehaviour
    {
        [Header("死亡区域 Y 值")]
        public float clearY = -0.55f;

        float destroyY = -2f;

        [Header("max angular velocity")][SerializeField]
        private float maxAngularVelocity = 2;
        
        [Header("running state")]
        public ItemGameState itemGameState = ItemGameState.Normal;

        [Header("消除等待时间（秒）")] private float cleanWaitTime = 2;

        private Floater _floater;
        private Rigidbody _rigidbody;
        private Vector3 _backDestination;

        private float deadCounter = 0;
        public Dragbody dragbody;

        public MovementControl movementControl = MovementControl.NONE;
        public bool waitToClean => itemGameState == ItemGameState.Dead;
        
        private void Start()
        {
             _rigidbody = GetComponent<Rigidbody>();
             _rigidbody.maxAngularVelocity = 2;
             _floater = GetComponent<Floater>();
             dragbody = new Dragbody(_rigidbody);
        }

        private void Update()
        {
           CheckDeadZone();
        }
        

        private void FixedUpdate()
        {
            if (movementControl == MovementControl.SWIPE)
            {
                _rigidbody.velocity = dragbody.velocity;
            }
            UpdateBackMoving();
            UpdateCleaningObject();
        }



        public void SetDragging()
        {
            movementControl = MovementControl.SWIPE;
            _floater.enabled = false;
        }

        public void LoseDragging()
        {
            movementControl = MovementControl.NONE;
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
                GetComponent<Floater>().enabled = false;
                //lose dragging
                LoseDragging();
               // REMOVE EVENT
               var spawn = DenialSpawn.Instance;
                spawn.RemoveItem(this);
                //set min speedY when losing dragging
                if (_rigidbody.velocity.y > -0.1f)
                {
                    var _v = _rigidbody.velocity;
                    _v.y = -0.1f;
                    _rigidbody.velocity = _v;
                }
            }

            if (transform.position.y > clearY)
            {
                itemGameState = ItemGameState.Normal;
                GetComponent<Floater>().enabled = true;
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
/*                deadCounter += Time.fixedDeltaTime;
                if (deadCounter >= cleanWaitTime)
                {
                    CleanSelf();
                }*/

                if (transform.position.y < destroyY)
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
            dragbody.needRemove = true;
        }
        
       
    }
    
  
}
