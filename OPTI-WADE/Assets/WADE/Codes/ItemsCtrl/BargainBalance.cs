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

        [Header("单位重量 - 高度系数 Y轴")] [SerializeField]
        private float unitOffsetY = 0.03f;
        
        private void Start()
        {
            leftHand.SetBalance(this);
            rightHand.SetBalance(this);
            UpdateBalance();
        }


        [Header("平衡状态下高度")][SerializeField]
        private float balanceHeight = -.5f;

        public void UpdateBalance()
        {
            var lWeight = leftHand.GetHandWeight();
            var rWeight = rightHand.GetHandWeight();
            var absOffset = Mathf.Abs(lWeight - rWeight);
            var lower = lWeight >= rWeight ? leftHand : rightHand;
            var higher = lower == leftHand ? rightHand : leftHand;

            lower.UpdateLocalPosition(balanceHeight + absOffset / 2 * unitOffsetY);
            higher.UpdateLocalPosition(balanceHeight - absOffset / 2 * unitOffsetY);
            
        }
    }
}
