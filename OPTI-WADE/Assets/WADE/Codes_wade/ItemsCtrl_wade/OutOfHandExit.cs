using UnityEngine;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class OutOfHandExit : MonoBehaviour
    {
        public BargainHand _hand;

        public void Start()
        {
            _hand._exitBox = this.transform;
        }

        private void OnTriggerExit(Collider other)
        {
            var bargainItem = other.GetComponent<BargainItemBaseCtrl>();
            if (bargainItem != null && bargainItem.RunningState != ItemGameState.C_Animating)
            {
                _hand?.RemovePool(bargainItem);
            }
        }
    }
}
