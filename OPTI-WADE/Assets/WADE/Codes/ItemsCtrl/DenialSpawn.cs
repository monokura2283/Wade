using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Core;

namespace WADE.Codes.ItemsCtrl
{
    public class DenialSpawn : MonoBehaviourSingleton<DenialSpawn>
    {
        //hashtable may be
        private List<GameObject> _obstacles = new List<GameObject>();

        public void CollectItem(GameObject item)
        {
            _obstacles.Add(item);
        }

        public void RemoveItem(GameObject item)
        {
            _obstacles.Remove(item);
        }

    }
}
