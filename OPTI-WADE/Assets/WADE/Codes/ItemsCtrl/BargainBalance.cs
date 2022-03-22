using System;
using UnityEngine;

namespace WADE.Codes.ItemsCtrl
{
    public class BargainBalance : MonoBehaviour
    {
        [SerializeField]
        private BargainHand leftHand;
        [SerializeField]
        private BargainHand rightHand;

        private float maxHeight;

        private float minHeight;
        
        private void Start()
        {
            minHeight = leftHand.transform.parent.localPosition.y;
            maxHeight = rightHand.transform.parent.localPosition.y;
            
            leftHand.SetBalance(this);
            rightHand.SetBalance(this);
            UpdateBalance();
        }



        public void UpdateBalance()
        {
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
            
            
            
        }
    }
}
