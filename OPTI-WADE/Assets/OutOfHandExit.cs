using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.ItemsCtrl;

public class OutOfHandExit : MonoBehaviour
{
    public BargainHand _hand;
    private void OnTriggerExit(Collider other)
    {
        var bargainItem = other.GetComponent<BargainItemBaseCtrl>();
        if (bargainItem != null)
        {
            _hand?.RemovePool(bargainItem);
        }
    }
}
