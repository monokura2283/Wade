using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace WADE.Codes.ItemsCtrl
{
    public class BasicPropCtrl : MonoBehaviour
    {
        [SerializeField]
        private bool isLockZ = true;
        [SerializeField]
        private bool isLockRotation = false;

       [SerializeField] public  ItemStage itemStage = ItemStage.DenialStage;
        private void Reset()
        {
            var rigidbody = GetComponent<Rigidbody>();
            rigidbody.constraints = RigidbodyConstraints.None;
            if (isLockZ)
            {
                rigidbody.constraints = RigidbodyConstraints.FreezePositionZ;
            } 
            if (isLockRotation)
            {
                rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
            }
        }
       
    }


    public enum ItemStage
    {
        DenialStage
    }
}
