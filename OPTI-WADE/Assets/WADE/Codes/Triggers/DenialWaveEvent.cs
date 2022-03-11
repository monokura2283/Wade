using UnityEngine;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Triggers
{
    public class DenialWaveEvent : WadeTriggerEvent
    {
        
        public GameObject prefab;
        [Header("Spawn Position")]
        public Transform pivotPosition;
        /// <summary>
        ///  spawn the next round
        /// </summary>
        public override void WaveAction()
        {
            base.WaveAction();
            SpawnItem();
        }

        private void SpawnItem()
        {
            if (prefab != null)
            {
                var item = Instantiate(prefab,pivotPosition.position,prefab.transform.rotation);
                DenialSpawn.Instance.CollectItem(item);
            }
        }
    }
}
