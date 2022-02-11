using System;
using UnityEngine;

namespace WADE.Codes.ItemsCtrl
{
    public class AngerCollisionCtrl:MonoBehaviour
    {
        [SerializeField]
        private int CollisonCount = 0;

        [SerializeField] 
        private int maxCount = 3; // 

        [SerializeField] private AngerCollisionType _collisionType;
        private void OnCollisionEnter(Collision other)
        {
            var baseProp = other.collider.GetComponent<BasicPropCtrl>();
            var otherCollisionCtrl = other.collider.GetComponent<AngerCollisionCtrl>();
            if (baseProp != null && baseProp.itemStage == ItemStage.AngerStage)
            {
                if(_collisionType == otherCollisionCtrl._collisionType )
                    HandleAngerCollision();    
            }
        }

        private void HandleAngerCollision()
        {
            CollisonCount++;
            // todo visual change color placeholder
           var maRenderer =  gameObject.GetComponent<MeshRenderer>();
           float colorVal = 1.0f / 3 * CollisonCount;
           maRenderer.material.color = new Color(colorVal, colorVal, colorVal);
            
           // Over Water
           if (CollisonCount > 3)
           {
               FloatUp();
           }
        }

        private void FloatUp()
        {
            var rigidbody = GetComponent<Rigidbody>();
            rigidbody.AddForce(Vector3.up * Physics.gravity.y, ForceMode.Acceleration);
        }
    }

    public enum AngerCollisionType
    {
        CUBE,
        SPHERE
    }
}