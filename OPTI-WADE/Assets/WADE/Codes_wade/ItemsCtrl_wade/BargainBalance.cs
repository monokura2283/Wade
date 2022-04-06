using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.SoundSystem;
using WADE.Codes.Triggers;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class BargainBalance : MonoBehaviour
    {
        [SerializeField]
        private BargainHand leftHand;
        [SerializeField]
        private BargainHand rightHand;

        [SerializeField] private SoundEventAsset switchHandSoundEvent;

        [SerializeField] private BargainThrowStairsEvent bargainThrowStairsEvent;
        [SerializeField] private BargainTriggerEvent bargainTriggerEvent;
        
        private float maxHeight;
        private float minHeight;

        private int leftMass;
        private int rightMass;
        private float timer = 0;

        private bool isNeedUpdateBalance = false;
        public bool isActive = true;

        enum BalanceStatus
        {
            LeftDown,
            RightDown,
            Balanced
        }

        private BalanceStatus balanceStatus = BalanceStatus.RightDown;
        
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
            if (!isActive)
            {
                return;
            }

            var lWeight = leftHand.GetHandWeight();
            var rWeight = rightHand.GetHandWeight();
            //var absOffset = Mathf.Abs(lWeight - rWeight);
            //var lower = lWeight >= rWeight ? leftHand : rightHand;
            //var higher = lower == leftHand ? rightHand : leftHand;

            if (lWeight > rWeight && balanceStatus!=BalanceStatus.LeftDown)
            {
                leftHand.UpdateLocalPosition(minHeight);
                rightHand.UpdateLocalPosition(maxHeight);
                balanceStatus = BalanceStatus.LeftDown;
            }
            else if (lWeight < rWeight&& balanceStatus!=BalanceStatus.RightDown)
            {
                leftHand.UpdateLocalPosition(maxHeight);
                rightHand.UpdateLocalPosition(minHeight);
                balanceStatus = BalanceStatus.RightDown;
            }
            else if(lWeight == rWeight && balanceStatus!=BalanceStatus.Balanced)
            {
                leftHand.UpdateLocalPosition((maxHeight + minHeight)/2f);
                rightHand.UpdateLocalPosition((maxHeight + minHeight)/2f);
                balanceStatus = BalanceStatus.Balanced;
            }

            leftMass = lWeight;
            rightMass = rWeight;

            isNeedUpdateBalance = false;


            if (isActive &&
                balanceStatus == BalanceStatus.Balanced &&
                leftHand.transform.localPosition.y.Equals(rightHand.transform.localPosition.y))
            {
                isActive = false;
                WADECharacterController.Instance.Mover.EnableMovement();
                WADECharacterController.Instance.transform.parent = null;
                //disable trigger
                bargainThrowStairsEvent.gameObject.SetActive(false);
                bargainTriggerEvent.gameObject.SetActive(false);
                //todo: disable interaction with all feathers & change mat
                //sfx
            }
            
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
    }
}
