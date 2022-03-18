using System.Collections.Generic;
using UnityEngine;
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
        }

        private void SpawnItem()
        {
           _spawner.SpawnBubble();
        }
    }
}
