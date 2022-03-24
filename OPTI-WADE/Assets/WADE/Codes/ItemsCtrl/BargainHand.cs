using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace WADE.Codes.ItemsCtrl
{
    public class BargainHand : MonoBehaviour
    {
        [Header("手类型")]
        public HandType hand;

        public List<BargainItemBaseCtrl> onHandPool;
        [Header("初始重量")][SerializeField] private int originalMass = 3;
        
        [Header("物品重量")]
        private int totalMass = 0;

        private BargainBalance _balance;
        private BoxCollider _collider;
        public Transform _exitBox;
        
        private void Start()
        {
            onHandPool = new List<BargainItemBaseCtrl>();
            var parentRigidbody = transform.GetComponentInParent<Rigidbody>();
            _collider = transform.GetComponentInParent<BoxCollider>();
            if (parentRigidbody == null)
            {
                parentRigidbody = transform.parent.gameObject.AddComponent<Rigidbody>();
                parentRigidbody.useGravity = false;
                parentRigidbody.isKinematic = true;
            }
        }

        private void OnTriggerStay(Collider other)
        {
            var bargainItem = other.GetComponent<BargainItemBaseCtrl>();
            if (bargainItem != null && bargainItem.RunningState == ItemGameState.C_Falling)
            {
                 PushIntoPool(bargainItem);
            }
        } 

        public void PushIntoPool(BargainItemBaseCtrl item)
        {
            item.OnHandArea(this);
            if (!onHandPool.Contains(item))
            {
                onHandPool.Add(item);
                UpdateBoxScale();
            }
        }
         public void RemovePool(BargainItemBaseCtrl item)
        {
            if (onHandPool.Contains(item))
            {
                BreakAllJoints();
                onHandPool.Remove(item);
                UpdateBoxScale();
            }
        }

         public int GetHandWeight()
         {
             totalMass = 0;
             foreach (var itemBaseCtrl in onHandPool)
             {
                 totalMass += itemBaseCtrl.massValue;
             }

             return originalMass + totalMass;
         }
        

         public void SetBalance(BargainBalance balance)
         {
             _balance = balance;
         }

         public void UpdateLocalPosition(float positionY)
         {
             var parent = transform.parent;
             var pos = parent.localPosition;
             pos.y = positionY;

             parent.DOLocalMoveY(positionY, 1.5f).SetEase(Ease.OutBack).
                 OnStart(() =>
                 {
                     onHandPool.ForEach(ctrl => ctrl.SwitchRunningState(ItemGameState.C_Animating));
                 }).OnComplete(() =>
                 {
                   onHandPool.ForEach(ctrl => ctrl.SwitchRunningState(ItemGameState.C_OnHand));  
                 });

         }
        
         /// <summary>
         ///  update the exit box position in y 
         /// </summary>
         private void UpdateBoxScale()
         {
             float topY = 1;
             if (onHandPool.Count > 0)
             {
                  topY = onHandPool[0].GetColliderHeight();
                 foreach (var fishItem in onHandPool)
                 {
                     var itemHeight =fishItem.GetColliderHeight();
                     if (itemHeight < topY)
                     {
                         topY = itemHeight;
                     }
                 }
             }
          
            // update enter box
             var platformYMin = transform.position.y - _collider.center.y -0.1f / 2;
             topY = topY < platformYMin ? topY : platformYMin;
             var targetSize = Mathf.Abs(topY - transform.position.y) * 2;
             var size = _collider.size;
             size.y = targetSize;
             _collider.size = size;
             
             // update exit box

             _exitBox.GetComponent<BoxCollider>().size = _collider.size + Vector3.up * 0.11f;
         }
         
         public  bool AllInJoints()
         {
             foreach (var bargainItemBaseCtrl in onHandPool)
             {
                 if (!bargainItemBaseCtrl.GetComponent<FixedJoint>())
                 {
                     if (bargainItemBaseCtrl.isNotMoving)
                     {
                         bargainItemBaseCtrl.AddJoints();
                         break;
                     }
                     return false;
                 }
             }
             return true;
         }


         public void BreakAllJoints()
         {
             foreach (var bargainItemBaseCtrl in onHandPool)
             {
                 // var offsetY = Mathf.Abs(bargainItemBaseCtrl.transform.position.y - this.transform.position.y);
                 // if (offsetY > 0.12f)
                 {
                     bargainItemBaseCtrl.RemoveJoint();
                 }
             }
         }
         
        public enum HandType
        {
            LEFT,
            RIGHT,
        }
        
    }
    
}
