using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Triggers
{
    public class DepressionWaveEvent : WadeTriggerEvent
    {
        
        public List<GameObject> _prefabs = new List<GameObject>();
        public List<Transform> _pivots = new List<Transform>();
        private int maxCount;
        private int count;

        private void Start()
        {
            //  unable items
            maxCount = _prefabs.Count;
        }
        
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
            foreach (var prefab in _prefabs)
            {
                var item = Instantiate(prefab,_pivots[count].position,prefab.transform.rotation);
                item.name = prefab.name + "_" + count;
                count++;
            }
        }
    }
}
