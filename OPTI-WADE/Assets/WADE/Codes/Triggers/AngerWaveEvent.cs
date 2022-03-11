using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Triggers
{
    public class AngerWaveEvent : WadeTriggerEvent
    {
        [Header("Groups")]
        public List<GameObject> _prefabs = new List<GameObject>();
        public  List<Transform> _pivots = new List<Transform>();
       
        private int maxCount;
        private int count;
      
        
        private void Start()
        {
            //  unable items
            maxCount = _prefabs.Count;
        }
      
        public override void WaveAction()
        {
            base.WaveAction();
            SpawnItem();
        }
        private void SpawnItem()
        {
            foreach (var prefab in _prefabs)
            {
                var spawnPos = _pivots[count].position;
                var item = Instantiate(prefab,spawnPos,Quaternion.identity);
                item.GetComponent<AngerItemBaseCtrl>().SetSpawnPosition(spawnPos);
                item.name = prefab.name + "_" + count;
                count++;
            }
        }
    }
}
