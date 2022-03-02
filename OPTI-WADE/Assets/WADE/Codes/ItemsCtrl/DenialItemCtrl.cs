using System;
using UnityEngine;

namespace WADE.Codes.ItemsCtrl
{
    public class DenialItemCtrl : MonoBehaviour
    {
        public float clearY = -0.75f;
        public bool cleared = false;

        [Header("max angular velocity")][SerializeField]
        private float maxAngularVelocity = 2;
        
        [Header("running state")]
        public ItemGameState gameState = ItemGameState.Normal;

        private Floater.Floater _floater;
        private Rigidbody _rigidbody;
        private Vector3 _backDestination;
        private void Start()
        {
             _rigidbody = GetComponent<Rigidbody>();
             _rigidbody.maxAngularVelocity = 2;
             _floater = GetComponent<Floater.Floater>();
        }

        private void Update()
        {
            if (!cleared && transform.position.y < clearY)
            {
                cleared = true;
                gameState = ItemGameState.Dead;
                GetComponent<Rigidbody>().velocity = -Vector3.up;
                GetComponent<Floater.Floater>().enabled = false;
                Invoke("CleanSelf",2);
            }
        }

        void CleanSelf()
        {
            Destroy(gameObject);
        }
        
        
        public void ThrowBack(Vector3 backPosition)
        {
            gameState = ItemGameState.Return;
            _floater.enabled = false;
            _rigidbody.velocity = Vector3.zero;
            var revertDir = (backPosition - transform.position).normalized;
            _rigidbody.velocity = revertDir;
            _backDestination = backPosition;
        }

        private void FixedUpdate()
        {
           UpdateBackMoving();
        }


        private void UpdateBackMoving()
        {
            float factor = 1;
            if (gameState == ItemGameState.Return)
            {
                var dist =  Vector2.Distance(_backDestination, transform.position);
                if (dist < .8)
                {
                    factor = dist;
                }
                
                if (dist < 0.3)
                {
                    factor = 0;
                    gameState = ItemGameState.Normal;
                }
               
                _rigidbody.velocity = (_backDestination - transform.position).normalized * factor ;
            }
        }

        public void SetDragging()
        {
            gameState = ItemGameState.Dragging;
            _floater.enabled = false;
        }

        public void LoseDragging()
        {
            if (gameState != ItemGameState.Dead)
            {
                gameState = ItemGameState.Normal;
                _floater.enabled = true;
            }
        }
    }
}
