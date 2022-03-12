using System;
using System.Collections.Generic;
using UnityEngine;

namespace WADE.Codes.ItemsCtrl
{
    public class BargainHand : MonoBehaviour
    {
        [Header("手类型")]
        public HandType hand;

        public List<BargainItemBaseCtrl> onHandPool;
        [Header("初始重量")] private int orignalMass = 3;
        
        [Header("物品重量")]
        private float totalMass = 0;

        private BargainBalance _balance;
        
        private void Start()
        {
            onHandPool = new List<BargainItemBaseCtrl>();
        }

        private void OnTriggerStay(Collider other)
        {
            var bargainItem = other.GetComponent<BargainItemBaseCtrl>();
            if (bargainItem != null)
            {
                PushIntoPool(bargainItem);
            }
        }


        public void PushIntoPool(BargainItemBaseCtrl item)
        {
            item.OnHandArea();
            onHandPool.Add(item);
            _balance.UpdateBalance();

        }
         public void RemovePool(BargainItemBaseCtrl item)
        {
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

             return orignalMass + totalMass;
         }


         public void SetBalance(BargainBalance balance)
         {
             _balance = balance;
         }

         public void UpdatePosition(float positionY)
         {
             var pos = transform.position;
             pos.y = positionY;
             transform.position = pos;
         }
         
        public enum HandType
        {
            LEFT,
            RIGHT,
        }
        
    }
    
}
