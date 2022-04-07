using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using WADE.Codes;
using WADE.Codes.Triggers;
using WADE.Codes_wade.ItemsCtrl_wade;
using Random = UnityEngine.Random;

namespace WADE.Codes_wade.Triggers_wade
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
              var spawnPos = GetRandomPointInsideCollider(pivot.GetComponent<BoxCollider>());
              spawnPos.z = pivot.position.z;
              var item = Instantiate(prefab,spawnPos,prefab.transform.rotation);
              item.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
              item.SetActive(false);
              item.GetComponent<BargainItemBaseCtrl>().SetSpawnPosition(spawnPos);
              _spawner.AddBargainItem(item.GetComponent<BargainItemBaseCtrl>());
          }
          _spawner.StartSpawn();
      }
      
      
      private Vector3 GetRandomPointInsideCollider( BoxCollider boxCollider )
      {
          Vector3 extents = boxCollider.size / 2f;
          Vector3 point = new Vector3(
              Random.Range( -extents.x, extents.x ),
              Random.Range( -extents.y, extents.y ),
              Random.Range( -extents.z, extents.z )
          )  + boxCollider.center;
          return boxCollider.transform.TransformPoint( point );
      }
      
      
    }
}
