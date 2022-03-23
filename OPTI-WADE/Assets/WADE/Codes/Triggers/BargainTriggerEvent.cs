using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Triggers
{
    public class BargainTriggerEvent : WadeTriggerEvent
    {
      [Header("Fish Prefabs")]
      public List<GameObject> _prefabs = new List<GameObject>();

      public CinemachineVirtualCamera bargainStageCamera;
      
      public Transform pivot;
      private BargainSpawner _spawner;
      public override void WaveAction()
      {
          //spawn
          base.WaveAction();
          _spawner = BargainSpawner.Instance;
          SpawnItem();
          //change camera
          bargainStageCamera.gameObject.SetActive(true);
      }
      private void SpawnItem()
      {
          foreach (var prefab in _prefabs)
          {
              var spawnPos = pivot.position;
              var item = Instantiate(prefab,spawnPos,prefab.transform.rotation);
              item.SetActive(false);
              item.GetComponent<BargainItemBaseCtrl>().SetSpawnPosition(spawnPos);
              item.name = prefab.name + "_" + Time.frameCount;
              _spawner.AddBargainItem(item.GetComponent<BargainItemBaseCtrl>());
          }
          _spawner.StartSpawn();
      }
    }
}
