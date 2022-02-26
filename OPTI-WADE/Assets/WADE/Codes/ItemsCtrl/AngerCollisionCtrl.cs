using System;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Gameplay;

namespace WADE.Codes.ItemsCtrl
{
    public class AngerCollisionCtrl:MonoBehaviour
    {
        [SerializeField]
        private int collisionCount = 0;

        [SerializeField] private AngerCollisionType _collisionType;

        private AngerItemBaseCtrl _angerItemBase;
        
        private void Start()
        {
            _angerItemBase = GetComponent<AngerItemBaseCtrl>();
        }

        private void OnTriggerEnter(Collider other)
        {
            var baseProp = other.GetComponent<BasicPropCtrl>();
            var otherCollisionCtrl = other.GetComponent<AngerCollisionCtrl>();
            if (baseProp != null && baseProp.itemStage == ItemStage.AngerStage)
            {
                HandleAngerCollision();  
                otherCollisionCtrl.HandleAngerCollision();   
            }
        }

        /// <summary>
        ///  3 times
        /// </summary>
        public void HandleAngerCollision()
        {
            collisionCount++;
           
            // todo visual change color placeholder
           var maRenderer =  gameObject.GetComponent<MeshRenderer>();
           float colorVal = 1.0f / 3 * collisionCount;
           maRenderer.material.color = new Color(colorVal, colorVal, colorVal);

           if (collisionCount >= _angerItemBase.CollisionMaxCount)
           {
               var angerState =  WADEGameMain.Instance._setting.GetComponent<AngerLogicState>();
               _angerItemBase.CrushItem(angerState.blackHolePoint.position);
           }
        }
    }

    public enum AngerCollisionType
    {
        CUBE,
        SPHERE
    }
}