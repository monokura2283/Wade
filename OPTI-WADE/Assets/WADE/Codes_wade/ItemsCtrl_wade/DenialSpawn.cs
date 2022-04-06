using System.Collections.Generic;
using Forrest.Codes.Util.MessageManager;
using UnityEngine;
using WADE.Codes.Core;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class DenialSpawn : MonoBehaviourSingleton<DenialSpawn>,IFogRemover
    {
        //hashtable may be
        [SerializeField] private List<DenialItemCtrl> _obstacles = new List<DenialItemCtrl>();
        private int showCount = 6;
        private void Awake()
        {
            FogEventName =  $"REMOVE_FOG_A";
        }

        public void CollectItem(DenialItemCtrl item)
        {
            _obstacles.Add(item);
        }

        public void RemoveItem(DenialItemCtrl item)
        {
            if (_obstacles.Contains(item))
            {
                _obstacles.Remove(item);
                showCount--;
            }
          
            // remove fog trigger
            if (IsAllCleared())
            {
                MessageManager.SendMessage(FogEventName);
            }
        }

        public bool IsAllCleared()
        {
            if (showCount > 0) return false;
            if (_obstacles.Count == 0) return true;
            var item = _obstacles.Find(a => a.waitToClean == false);
            return item == null;
        }

        public string FogEventName { get; set; }
    }
}
