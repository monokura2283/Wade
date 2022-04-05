using System;
using UnityEngine;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.ItemsCtrl_wade;

namespace WADE.Codes.ItemsCtrl
{
    public class BargainBalance : MonoBehaviour
    {
        [SerializeField]
        private BargainHand leftHand;
        [SerializeField]
        private BargainHand rightHand;

        [SerializeField] private SoundEventAsset switchHandSoundEvent;

        private float maxHeight;
        private float minHeight;

        private int leftMass;
        private int rightMass;
        private float timer = 0;

        private bool isNeedUpdateBalance = false;
        
        private void Start()
        {
            minHeight = leftHand.transform.parent.localPosition.y;
            maxHeight = rightHand.transform.parent.localPosition.y;
            leftHand.SetBalance(this);
            rightHand.SetBalance(this);
            UpdateBalance();
        }

        private void FixedUpdate()
        {
            timer += Time.fixedDeltaTime;
            if ( timer > .5f)
            {
                if (!isNeedUpdateBalance && (leftMass != leftHand.GetHandWeight() || rightMass != rightHand.GetHandWeight()))
                {
                    isNeedUpdateBalance = true;
                }
                timer = 0;
                return;
            }
            
            if (isNeedUpdateBalance)
            {
                UpdateBalance();
            }
        }

        public void UpdateBalance()
        {
            if (!AllFeatherInJoints())
            {
                return;
            }
            
            var lWeight = leftHand.GetHandWeight();
            var rWeight = rightHand.GetHandWeight();
            //var absOffset = Mathf.Abs(lWeight - rWeight);
            //var lower = lWeight >= rWeight ? leftHand : rightHand;
            //var higher = lower == leftHand ? rightHand : leftHand;

            if (lWeight > rWeight)
            {
                leftHand.UpdateLocalPosition(minHeight);
                rightHand.UpdateLocalPosition(maxHeight);
            }
            else if (lWeight < rWeight)
            {
                leftHand.UpdateLocalPosition(maxHeight);
                rightHand.UpdateLocalPosition(minHeight);
            }
            else
            {
                leftHand.UpdateLocalPosition((maxHeight + minHeight)/2f);
                rightHand.UpdateLocalPosition((maxHeight + minHeight)/2f);
            }

            leftMass = lWeight;
            rightMass = rWeight;

            isNeedUpdateBalance = false;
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

        
        private bool AllFeatherInJoints()
        {
            return leftHand.AllInJoints() && rightHand.AllInJoints();
        }
    }
}
