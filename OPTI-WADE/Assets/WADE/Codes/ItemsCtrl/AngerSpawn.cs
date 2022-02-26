using System;
using System.Collections.Generic;
using UnityEngine;

namespace WADE.Codes.ItemsCtrl
{
    public class AngerSpawn : MonoBehaviour
    {
        private List<GameObject> _itemPairs = new List<GameObject>();

        private void Start()
        {
            foreach (var itemPair in _itemPairs)
            {
                itemPair.gameObject.SetActive(false);
            }
        }


        void Spawn()
        {
            m 
        }

      
    }
}
