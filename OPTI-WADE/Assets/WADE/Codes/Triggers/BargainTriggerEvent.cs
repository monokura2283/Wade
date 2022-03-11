using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Triggers
{
    public class BargainTriggerEvent : WadeTriggerEvent
    {
      [Header("Fish Prefabs")]
      public List<GameObject> _prefabs = new List<GameObject>();

      public Transform pivot;

      
      
      public override void WaveAction()
      {
          base.WaveAction();
          SpawnItem();
      }
      private void SpawnItem()
      {
          foreach (var prefab in _prefabs)
          {
              var spawnPos = pivot.position;
              var item = Instantiate(prefab,spawnPos,Quaternion.identity);
              item.SetActive(false);
              item.GetComponent<BargainItemBaseCtrl>().SetSpawnPosition(spawnPos);
              item.name = prefab.name + "_" + Time.frameCount;
          }
      }
    }
}
