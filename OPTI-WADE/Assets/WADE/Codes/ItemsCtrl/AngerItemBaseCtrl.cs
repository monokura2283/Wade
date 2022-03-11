using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Gameplay;

namespace WADE.Codes.ItemsCtrl
{
    public class AngerItemBaseCtrl : MonoBehaviour
    {
        [Header("碰撞次数")]
        [SerializeField]        
        private int collisionMaxCount = 3; // 
        [Header("刚体参数")]
        [SerializeField] private float draggingDrag = 5;
        [SerializeField] private float idleDrag = 30;
        [Header("运行时状态")]
        [SerializeField] private ItemGameState itemRunningState;
       [HideInInspector] public int CollisionMaxCount => collisionMaxCount;

        private Floater.Floater _floater;
        private Rigidbody _rigidbody;
        private Vector3 _backDestination;
        
        private void Start()
        {
            itemRunningState = ItemGameState.Normal;
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.maxAngularVelocity = 2;
            _floater = GetComponent<Floater.Floater>();
        }

        void CleanSelf()
        {
            Destroy(gameObject);
        }

        public void CrushItem(Vector3 destination)
        {
            _floater.enabled = false;
            _rigidbody.useGravity = true;
        }

     
        
        /// <summary>
        ///  change the drag
        /// </summary>
        public void SetDragging()
        {
            _rigidbody.drag = draggingDrag;
        }
        
      


        public bool IsDead()
        {
            return itemRunningState == ItemGameState.Dead;
        }

        public void LoseDragging()
        {
            itemRunningState = ItemGameState.Normal;
            _rigidbody.drag = idleDrag;
        }

        #region MovingBack

        private void UpdateBackMoving()
        {
            float factor = 1;
            if (itemRunningState == ItemGameState.Return)
            {
                var dist =  Vector2.Distance(_backDestination, transform.position);
                if (dist < .8)
                {
                    factor = dist;
                }
 
                _rigidbody.velocity = (_backDestination - transform.position).normalized * factor ;
            }
        }
        
        public void ThrowBack(Vector3 backPosition)
        {
            itemRunningState = ItemGameState.Return;
            _floater.enabled = false;
            _rigidbody.velocity = Vector3.zero;
            var revertDir = (backPosition - transform.position).normalized;
            _rigidbody.velocity = revertDir;
            _backDestination = backPosition;
        }

        #endregion    
    }
    
    
}
