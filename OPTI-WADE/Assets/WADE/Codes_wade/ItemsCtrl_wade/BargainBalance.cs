using System;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.SoundSystem;
using WADE.Codes.Triggers;
using WADE.Codes_wade.SoundSystem_wade;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class BargainBalance : MonoBehaviour
    {
        [SerializeField]
        private BargainHand leftHand;
        [SerializeField]
        private BargainHand rightHand;

        [SerializeField] private SoundEventAsset switchHandSoundEvent;

        public BargainThrowStairsEvent bargainThrowStairsEvent;
        public BargainTriggerEvent bargainTriggerEvent;
        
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

        private BalanceStatus balanceStatus = BalanceStatus.RightDown;
        
        private void Start()
        {
            balanceStatus = BalanceStatus.LeftDown;
            minHeight = leftHand.transform.parent.localPosition.y;
            maxHeight = rightHand.transform.parent.localPosition.y;
            leftHand.SetBalance(this);
            rightHand.SetBalance(this);
            UpdateBalance();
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

        public void UpdateBalance()
        {
            var lWeight = leftHand.GetHandWeight();
            var rWeight = rightHand.GetHandWeight();
            var newBalanceStatus = lWeight == rWeight ? BalanceStatus.RightDown :
                lWeight > rWeight ? BalanceStatus.LeftDown : BalanceStatus.RightDown;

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
                    leftHand.UpdateLocalPosition((maxHeight + minHeight)/2f);//detach character
                    rightHand.UpdateLocalPosition((maxHeight + minHeight)/2f);
                    break;
            }

            if (newBalanceStatus != balanceStatus)
            {
                SoundManager.PlayAudio(switchHandSoundEvent);
            }

            balanceStatus = newBalanceStatus;
            leftMass = lWeight;
            rightMass = rWeight;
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
        
        
        
        //effect
        
    }
}
