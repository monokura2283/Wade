using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.ItemsCtrl;
using WADE.Codes_wade.ItemsCtrl_wade;

namespace WADE.Codes.Triggers
{
    public class AngerWaveEvent : WadeTriggerEvent
    {
        [Header("Groups")]
        public List<GameObject> _prefabs = new List<GameObject>();
        public  List<Transform> _pivots = new List<Transform>();
        private int count;

        private AngerSpawn _spawn;
        
     
        public override void WaveAction()
        {
            base.WaveAction();
            SpawnItem();
        }
        private void SpawnItem()
        {
            if (_spawn == null) _spawn = AngerSpawn.Instance;
            
            foreach (var prefab in _prefabs)
            {
                var spawnPos = _pivots[count].position;
                var item = Instantiate(prefab,spawnPos,Quaternion.identity);
                item.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
                var ctrl = item.GetComponent<AngerItemBaseCtrl>();
                ctrl.SetSpawnPosition(spawnPos);
                item.name = prefab.name + "_" + count;
                count++;
                _spawn.CollectItem(ctrl);
            }
        }
    }
}
