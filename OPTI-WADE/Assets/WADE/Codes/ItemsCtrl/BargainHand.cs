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
        
        private void Start()
        {
            onHandPool = new List<BargainItemBaseCtrl>();
            var parentRigidbody = transform.GetComponentInParent<Rigidbody>();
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

        void PushIntoPool(BargainItemBaseCtrl item)
        {
            if (!onHandPool.Contains(item))
            {
                item.OnHandArea(this);
                onHandPool.Add(item);
            }
        }
         public void RemovePool(BargainItemBaseCtrl item)
        {
            if (onHandPool.Contains(item))
            {
                onHandPool.Remove(item);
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
             
             parent.DOLocalMoveY(positionY, 1.5f).SetEase(Ease.OutBack);
             //parent.localPosition = pos;
         }
         
        public enum HandType
        {
            LEFT,
            RIGHT,
        }
        
    }
    
}
