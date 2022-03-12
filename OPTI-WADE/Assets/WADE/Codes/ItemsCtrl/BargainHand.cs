using System;
using System.Collections.Generic;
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
        private float totalMass = 0;

        private BargainBalance _balance;
        
        private void Start()
        {
            onHandPool = new List<BargainItemBaseCtrl>();
        }

        private void OnTriggerEnter(Collider other)
        {
            var bargainItem = other.GetComponent<BargainItemBaseCtrl>();
            if (bargainItem != null)
            {
                PushIntoPool(bargainItem);
            }
        } 
        private void OnTriggerExit(Collider other)
        {
            var bargainItem = other.GetComponent<BargainItemBaseCtrl>();
            if (bargainItem != null)
            {
                RemovePool(bargainItem);
            }
        }


        public void PushIntoPool(BargainItemBaseCtrl item)
        {
            item.OnHandArea();
            item.transform.SetParent(this.transform);
            onHandPool.Add(item);
            _balance.UpdateBalance();

        }
         public void RemovePool(BargainItemBaseCtrl item)
        {
            item.transform.SetParent(null);
            onHandPool.Remove(item);
            _balance.UpdateBalance();

        }

         public float GetHandWeight()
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
             parent.localPosition = pos;
         }
         
        public enum HandType
        {
            LEFT,
            RIGHT,
        }
        
    }
    
}
