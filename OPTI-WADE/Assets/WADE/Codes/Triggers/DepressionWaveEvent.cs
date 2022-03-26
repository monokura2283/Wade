using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Triggers
{
    public class DepressionWaveEvent : WadeTriggerEvent
    {
        
        private DepressionSpawner _spawner;
       
        /// <summary>
        ///  spawn the next round
        /// </summary>
        public override void WaveAction()
        {
            base.WaveAction();
            _spawner = DepressionSpawner.Instance;
            SpawnItem();
            WADECharacterController.Instance.CanManualMove = false;
            WADECharacterController.Instance.MakeFixed(); 
            WADECharacterController.Instance.GetComponent<Collider>().isTrigger = false;
        }

        private void SpawnItem()
        {
           _spawner.SpawnBubble();
        }
    }
}
