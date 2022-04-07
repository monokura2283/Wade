using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Character;
using WADE.Codes.ItemsCtrl;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.SoundSystem_wade;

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
        public Transform handsLeftMark;
        public Transform handsRightMark;
        
        private float seaPlaneY = -0.2f;
        private float extraHeightAboveTopFeather = 0.1f;

        public BargainBalance bargainBalance;
        
        [SerializeField]private SoundEventAsset clearSoundEvent;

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
             parent.DOKill();
             parent.DOLocalMoveY(positionY, 3f).SetEase(Ease.InOutCubic).OnComplete(() =>
             {
                 // if (detachCharacter)
                 // {
                 //     WADECharacterController.Instance.Mover.EnableMovement();
                 //     WADECharacterController.Instance.transform.parent = null;
                 //     //disable trigger and balance
                 //     bargainBalance.bargainThrowStairsEvent.gameObject.SetActive(false);
                 //     bargainBalance.bargainTriggerEvent.gameObject.SetActive(false);
                 //   //  bargainBalance.isActive = false;
                 //     //todo: disable interaction with all feathers & change mat
                 //     //sfx
                 //     SoundManager.PlayAudio(clearSoundEvent);
                 // }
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
         
       

       
         
         
         /*start of slots*/
         int GetFeathersCount()
         {
             return onHandFeathers.Count;
         }
         
         
         public bool IsInRange(Vector3 position)
         {
             if (position.y < seaPlaneY) return false;

             //todo make dynamic change
             if (position.y > (slotList[GetFeathersCount()].transform.position.y - extraHeightAboveTopFeather))
                 return false;
             
             return hand == HandType.LEFT
                 ? (position.x > handsCenterMark.transform.position.x)
                 : (position.x < handsCenterMark.transform.position.x);
         }
         
         public float CatchFeather(BargainItemBaseCtrl feather)//return the distance between the feather and the slot
         {
             if (!onHandFeathers.Contains(feather))
             {
                 feather.transform.parent = slotList[GetFeathersCount()];
                 onHandFeathers.Add(feather);
                 return feather.transform.localPosition.magnitude;
             }
             return -1;
         }
         
         
         void UpdateFeathersInSlots()
         {
             for (int i = 0; i < onHandFeathers.Count; i++)
             {
                     onHandFeathers[i].transform.parent = slotList[i];
                     onHandFeathers[i].transform.DOLocalMove(Vector3.zero, 0.5f).SetEase(Ease.InOutCubic).OnComplete(() =>
                     {
                         _balance.UpdateBalance();
                     });
             }

             if (onHandFeathers.Count == 0)
             {
                 _balance.UpdateBalance();
             }
         }
         
         
         public void RemoveFeather(BargainItemBaseCtrl feather)
         {
             if (onHandFeathers.Contains(feather))
             {
                 feather.GetComponent<BargainItemSelfSwing>().StopSwing(0.5f);
                 onHandFeathers.Remove(feather);
             }
             UpdateFeathersInSlots();
         }
         
         /*end of slots*/
        public enum HandType
        {
            LEFT,
            RIGHT,
        }
        
    }
    
}
