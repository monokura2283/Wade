using System;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Core;
using WADE.Codes_wade.ItemsCtrl_wade;

namespace WADE.Codes.ItemsCtrl
{
    public class AngerSpawn : MonoBehaviourSingleton<AngerSpawn>
    {
       private List<AngerItemBaseCtrl> _obstacles = new List<AngerItemBaseCtrl>();
     
        public void CollectItem(AngerItemBaseCtrl item)
        {
            _obstacles.Add(item);
        }

        public void RemoveItem(AngerItemBaseCtrl item)
        {
            _obstacles.Remove(item);
        }
       

        public bool IsAllCleared()
        {
            if (_obstacles.Count == 0) return true;
            var item = _obstacles.Find(a => !a.IsDead());
            return item == null;
        }
    }
}
