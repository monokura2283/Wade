using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class BargainHand : MonoBehaviour
    {
        [Header("手类型")]
        public HandType hand;

         public List<BargainItemBaseCtrl> onHandFeathers;
        [Header("初始重量")][SerializeField] private int originalMass = 3;
        
        [Header("物品重量")]
        private int totalMass = 0;

        private BargainBalance _balance;
        private BoxCollider _collider;
        public Transform _exitBox;
        
        [Header("Slots Control")]
        private int slotsMaxNumber = 5;
        public List<Transform> slotList;
        public Transform handsCenterMark;
    
        private float seaPlaneY = -0.2f;
        private float extraHeightAboveTopFeather = 0.1f;
        
        private void Start()
        {
            onHandFeathers = new List<BargainItemBaseCtrl>();
            var parentRigidbody = transform.GetComponentInParent<Rigidbody>();
            _collider = transform.GetComponentInParent<BoxCollider>();
            if (parentRigidbody == null)
            {
                parentRigidbody = transform.parent.gameObject.AddComponent<Rigidbody>();
                parentRigidbody.useGravity = false;
                parentRigidbody.isKinematic = true;
            }

            onHandFeathers = new List<BargainItemBaseCtrl>();
        }

        private void OnTriggerStay(Collider other)
        {
            return;
            var bargainItem = other.GetComponent<BargainItemBaseCtrl>();
            if (bargainItem != null && bargainItem.RunningState == ItemGameState.C_Falling)
            {
                 PushIntoPool(bargainItem);
            }
        } 

        public void PushIntoPool(BargainItemBaseCtrl item)
        {
            if (!onHandFeathers.Contains(item))
            {
                onHandFeathers.Add(item);
                UpdateBoxScale();
            }
        }
         public void RemovePool(BargainItemBaseCtrl item)
        {
            if (onHandFeathers.Contains(item))
            {
                BreakAllJoints();
                onHandFeathers.Remove(item);
                UpdateBoxScale();
            }
        }

         public int GetHandWeight()
         {
             totalMass = 0;
             foreach (var itemBaseCtrl in onHandFeathers)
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
                     onHandFeathers.ForEach(ctrl => ctrl.SwitchRunningState(ItemGameState.C_Animating));
                 }).OnComplete(() =>
                 {
                   onHandFeathers.ForEach(ctrl => ctrl.SwitchRunningState(ItemGameState.C_OnHand));  
                 });

         }
        
         /// <summary>
         ///  update the exit box position in y 
         /// </summary>
         private void UpdateBoxScale()
         {
             float topY = 1;
             if (onHandFeathers.Count > 0)
             {
                  topY = onHandFeathers[0].GetColliderHeight();
                 foreach (var fishItem in onHandFeathers)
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

         }
         
         public  bool AllInJoints()
         {
             foreach (var bargainItemBaseCtrl in onHandFeathers)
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
             foreach (var bargainItemBaseCtrl in onHandFeathers)
             {
                 // var offsetY = Mathf.Abs(bargainItemBaseCtrl.transform.position.y - this.transform.position.y);
                 // if (offsetY > 0.12f)
                 {
                     bargainItemBaseCtrl.RemoveJoint();
                 }
             }
         }
         
         
         /*start of slots*/
         int GetFeathersCount()
         {
             return onHandFeathers.Count;
         }
         
         
         public bool IsInRange(Vector3 position)
         {
             if (position.y < seaPlaneY) return false;

             //todo make dynamic change
             if (position.y > (slotList[GetFeathersCount()].transform.position.y + extraHeightAboveTopFeather))
                 return false;
             
             return hand == HandType.LEFT
                 ? (position.x > handsCenterMark.GetSiblingIndex())
                 : (position.x < handsCenterMark.GetSiblingIndex());
         }
         
         public void CatchFeather(BargainItemBaseCtrl feather)
         {
             if (!onHandFeathers.Contains(feather))
             {
                 feather.transform.parent = slotList[GetFeathersCount()];
                 onHandFeathers.Add(feather);
                 feather.transform.DOLocalMove(Vector3.zero, 1f).SetEase(Ease.InCubic).OnComplete(() =>
                 {
                     _balance.UpdateBalance();
                 });
             }
             //todo: feather swing down animation
           
         }
         
         
         void UpdateFeathersInSlots()
         {
             for (int i = 0; i < onHandFeathers.Count; i++)
             {
                     onHandFeathers[i].transform.parent = slotList[i];
                     onHandFeathers[i].transform.DOLocalMove(Vector3.zero, 0.3f).SetEase(Ease.InCubic);
             }
         }
         
         
         public void RemoveFeather(BargainItemBaseCtrl feather)
         {
             if (onHandFeathers.Contains(feather))
             {
                 onHandFeathers.Remove(feather);
             }
             UpdateFeathersInSlots();
            _balance.UpdateBalance();
         }
         
         /*end of slots*/
        public enum HandType
        {
            LEFT,
            RIGHT,
        }
        
    }
    
}
