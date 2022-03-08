using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Gameplay;

namespace WADE.Codes.ItemsCtrl
{
    public class AngerItemBaseCtrl : MonoBehaviour
    {
        [SerializeField]        
        private int collisionMaxCount = 3; // 

        [SerializeField] private ItemGameState itemRunningState;
        public int CollisionMaxCount => collisionMaxCount;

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
            GetComponent<Collider>().enabled = false;
            var rigidbody = GetComponent<Rigidbody>();
            if (rigidbody != null)
            {
                rigidbody.velocity = Vector3.zero;
                rigidbody.Sleep();
            }
            // float
            transform.DOMove(destination, 1.3f).OnComplete(() =>
            {
                CleanSelf();
                var stage = (AngerGameStage) WADEGameMain.Instance.currentStage;
                stage.CollectItem();
            });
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
        
        public void SetDragging()
        {
            
        }
        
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


        public bool IsDead()
        {
            return itemRunningState == ItemGameState.Dead;
        }

        public void LoseDragging()
        {
            itemRunningState = ItemGameState.Normal;
        }
    }
    
    
}
