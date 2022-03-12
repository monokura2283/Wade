using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.ItemsCtrl
{
    public class BargainSpawner : MonoBehaviourSingleton<BargainSpawner>
    {
        private List<BargainItemBaseCtrl> _group = new List<BargainItemBaseCtrl>();
        private float timerCounter = 0;
        private int index = 0;


        public void AddBargainItem(BargainItemBaseCtrl itemBaseCtrl)
        {
            _group.Add(itemBaseCtrl);
        }
        
        private void FixedUpdate()
        {
            timerCounter += Time.fixedTime;
            if (timerCounter > 2)
            {
                if (index < _group.Count)
                {
                    _group[index++].gameObject.SetActive(true);
                }
                timerCounter = 0;
            }
        }
    }
}
