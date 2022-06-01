using System;
using UnityEngine;
using UnityEngine.Events;
using WADE.Codes.CameraMrg;
using WADE.Codes.Character;
using WADE.Codes.SoundSystem;
using WADE.Codes.Triggers;
using WADE.Codes_wade.Character_wade;
using WADE.Codes_wade.SoundSystem_wade;
using WADE.Codes_wade.Triggers_wade;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class BargainBalance : MonoBehaviour
    {
        [SerializeField]
        private BargainHand leftHand;
        [SerializeField]
        private BargainHand rightHand;

        [SerializeField] private SoundEventAsset switchHandSoundEvent;
        //todo ...
        public BargainThrowStairsEvent bargainThrowStairsEvent;
        public BargainTriggerEvent bargainTriggerEvent;
        [SerializeField]private SoundEventAsset clearSoundEvent;

        private float maxHeight;
        private float minHeight;

        private int leftMass;
        private int rightMass;
        private float timer = 0;

        enum BalanceStatus
        {
            LeftDown,
            RightDown,
            Balanced
        }

        [SerializeField] private BalanceStatus balanceStatus = BalanceStatus.RightDown;
        
        [SerializeField] private UnityEvent OnBalancedEvent = new UnityEvent();

        private void Start()
        {
            balanceStatus = BalanceStatus.LeftDown;
            minHeight = leftHand.transform.parent.localPosition.y;
            maxHeight = rightHand.transform.parent.localPosition.y;
            leftHand.SetBalance(this);
            rightHand.SetBalance(this);
            UpdateBalance();
        }

        public void BindEvent()
        {
            OnBalancedEvent.AddListener(()=>
            {
                var player = WADECharacterController.Instance;
                player.Mover.EnableMovement();
                //player.transform.SetParent(null);
                player.GetComponent<OnHandCharacter>().DisableSyncWithHand();
                //disable trigger and balance
                Destroy(bargainThrowStairsEvent.gameObject);
                bargainTriggerEvent.gameObject.SetActive(false);
                //todo: disable interaction with all feathers & change mat
                foreach (var child in leftHand.onHandFeathers)
                {
                    child.GetComponent<BargainItemGreyOut>().GreyOut();
                }
                foreach (var child in rightHand.onHandFeathers)
                {
                    child.GetComponent<BargainItemGreyOut>().GreyOut();
                }
                //sfx
                SoundManager.PlayAudio(clearSoundEvent);
                //camera
                VirtualCamCtrl.Instance.ChangeToRightOffsetCamera();
            });
        }

        public void ClearEvent()
        {
            OnBalancedEvent.RemoveAllListeners();
        }
        private void FixedUpdate()
        {
            if (leftHand.onHandFeathers.Count == 0 && rightHand.onHandFeathers.Count == 0)
            {
                if (  leftMass != leftHand.GetHandWeight() || rightMass != rightHand.GetHandWeight())
                {
                    UpdateBalance();
                }
            }
        }

        private BalanceStatus oldBalanceStatus = BalanceStatus.RightDown;
        public void UpdateBalance()
        {
            var lWeight = leftHand.GetHandWeight();
            var rWeight = rightHand.GetHandWeight();
            var newBalanceStatus = lWeight == rWeight ? BalanceStatus.Balanced :
                lWeight > rWeight ? BalanceStatus.LeftDown : BalanceStatus.RightDown;

            if (newBalanceStatus != oldBalanceStatus)
            {
                switch (newBalanceStatus)
                {
                    case BalanceStatus.LeftDown:
                        leftHand.UpdateLocalPosition(minHeight);
                        rightHand.UpdateLocalPosition(maxHeight);
                        break;
                    case BalanceStatus.RightDown:
                        leftHand.UpdateLocalPosition(maxHeight);
                        rightHand.UpdateLocalPosition(minHeight);
                        break;
                    case BalanceStatus.Balanced:
                        leftHand.UpdateLocalPosition((maxHeight + minHeight)/2f, ()=> OnBalancedEvent?.Invoke());
                        rightHand.UpdateLocalPosition((maxHeight + minHeight)/2f);
                        break;
                }
            }
            

            if (newBalanceStatus != balanceStatus)
            {
                SoundManager.PlayAudio(switchHandSoundEvent);
            }
          
            balanceStatus = newBalanceStatus;
            leftMass = lWeight;
            rightMass = rWeight;

            oldBalanceStatus = newBalanceStatus;
        }


        /// <summary>
        ///   check if feather in the hand
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        public BargainHand IsInAnyHand(Vector3 pos)
        {
            if (leftHand.IsInRange(pos))
            {
                return leftHand;
            }
            return rightHand.IsInRange(pos) ? rightHand : null;
        }

        public bool IsBalanced()
        {
            return balanceStatus == BalanceStatus.Balanced;
        }
        
        
        
        //effect
        
    }
}
