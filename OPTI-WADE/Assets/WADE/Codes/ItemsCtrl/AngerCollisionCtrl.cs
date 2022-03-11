using System;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Gameplay;

namespace WADE.Codes.ItemsCtrl
{
    public class AngerCollisionCtrl:MonoBehaviour
    {
        [Header("当前碰撞次数")]
        [SerializeField]
        private int collisionCount = 0;
        [Header("碰撞类型， 一致类型才可生效")]
        [SerializeField] private AngerCollisionType _collisionType;

        private AngerItemBaseCtrl _angerItemBase;
        
        private void Start()
        {
            _angerItemBase = GetComponent<AngerItemBaseCtrl>();
        }

        private void OnCollisionEnter (Collision other)
        {
            var baseProp = other.transform.GetComponent<AngerItemBaseCtrl>();
            var otherCollisionCtrl = other.transform.GetComponent<AngerCollisionCtrl>();
            if (baseProp != null && _collisionType == otherCollisionCtrl._collisionType && other.relativeVelocity.magnitude > 1.5f)
            {
                collisionCount ++;
                HandleAngerCollision(collisionCount);  
                Debug.Log($"{gameObject.name} , {collisionCount}");
            }
        }

        /// <summary>
        ///  3 times
        /// </summary>
        private void HandleAngerCollision(int count)
        {
            collisionCount = count;
            
            // todo visual change color placeholder
           var maRenderer =  gameObject.GetComponent<MeshRenderer>();
           float colorVal = 1.0f / 3 * collisionCount;
           maRenderer.material.color = new Color(colorVal, colorVal, colorVal);

           // float up
           if (collisionCount >= _angerItemBase.CollisionMaxCount)
           {
               _angerItemBase.CrushItem(transform.position);
           }
        }
    }

    public enum AngerCollisionType
    {
        Conch,
        Marble,
        Vase
    }
}