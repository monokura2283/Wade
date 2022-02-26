using System;
using System.Collections.Generic;
using UnityEngine;

namespace WADE.Codes.ItemsCtrl
{
    public class AngerSpawn : MonoBehaviour
    {
        [SerializeField]
        private List<GameObject> _itemPairs = new List<GameObject>();
        public  List<GameObject> _spawnPivots = new List<GameObject>();
        private int maxCount;
        private int count;
        public int MaxCount => maxCount;

        private void Start()
        {
            //  unable items
            maxCount = _itemPairs.Count;
            foreach (var itemPair in _itemPairs)
            {
                itemPair.gameObject.SetActive(false);
            }
            SpawnItems();

        }

        /// <summary>
        ///  spawn by groups
        /// </summary>
        public void SpawnItems()
        {
            if (count < maxCount && count + 1 < maxCount)
            {
                _itemPairs[count].transform.position = _spawnPivots[count].transform.position;
                _itemPairs[count + 1].transform.position = _spawnPivots[count + 1].transform.position;
                _itemPairs[count].SetActive(true);
                _itemPairs[count + 1].SetActive(true);
                count += 2;
                Debug.Log($"Spawn Item Round{count / 2 }");
            }

        }

      
    }
}
