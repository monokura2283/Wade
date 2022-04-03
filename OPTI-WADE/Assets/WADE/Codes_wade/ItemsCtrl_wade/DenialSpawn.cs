using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Core;

namespace WADE.Codes.ItemsCtrl
{
    public class DenialSpawn : MonoBehaviourSingleton<DenialSpawn>
    {
        //hashtable may be
        [SerializeField] private List<DenialItemCtrl> _obstacles = new List<DenialItemCtrl>();

        public void CollectItem(DenialItemCtrl item)
        {
            _obstacles.Add(item);
        }

        public void RemoveItem(DenialItemCtrl item)
        {
            _obstacles.Remove(item);
        }

        public bool IsAllCleared()
        {
            if (_obstacles.Count == 0) return true;
            var item = _obstacles.Find(a => a.waitToClean == false);
            return item == null;
        }
        
    }
}
