using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.ItemsCtrl;
using WADE.Codes_wade.ItemsCtrl_wade;

namespace WADE.Codes.Triggers
{
    public class DenialWaveEvent : WadeTriggerEvent
    {
        
        public List<GameObject> _prefabs = new List<GameObject>();
        public List<Transform> _pivots = new List<Transform>();
        private int count;
        private DenialSpawn _spawn;
        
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
            if (_spawn == null)
            {
                _spawn = DenialSpawn.Instance;
            }
            
            foreach (var prefab in _prefabs)
            {
                var item = Instantiate(prefab,_pivots[count].position,prefab.transform.rotation);
                item.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
                item.name = prefab.name + "_" + count;
                count++;
                _spawn.CollectItem(item.GetComponent<DenialItemCtrl>());
            }
        }
    }
}
