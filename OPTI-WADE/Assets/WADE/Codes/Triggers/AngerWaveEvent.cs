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
                var item = Instantiate(prefab,_pivots[count].position,Quaternion.identity);
                DenialSpawn.Instance.CollectItem(item);
                count++;
            }
        }
    }
}
