using System;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using WADE.Codes.CameraMrg;
using WADE.Codes.Core;
using Random = UnityEngine.Random;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

namespace WADE.Codes.ItemsCtrl
{
    public class BargainSpawner : MonoBehaviourSingleton<BargainSpawner>
    {
        private List<BargainItemBaseCtrl> _group = new List<BargainItemBaseCtrl>();
      
        // 屏幕区域
        private Vector2 screenBounds;
        private Camera _wadeCamera;
        private Vector2 ScreenBounds => screenBounds;
        // load properties
        private bool isLoadedUp = false;
        private float roundWaitTime = 1f;        // round wait time
        private float timerCounter = 0;
        private int index = 0;

        private List<int> massSet = new List<int>() {3, 7, 14, 17, 27};

        private void Update()
        {
            CheckBounds();
        }

        void CheckBounds()
        {
            if (_wadeCamera == null)
            {
                _wadeCamera = WADEGameMain.Instance.wadeCamera;
            }

            if (_wadeCamera == null)
            {
                return;
            }
            
            var cam = _wadeCamera.GetComponent<Camera>();
            screenBounds = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, cam.transform.position.z));
            var right = cam.ScreenToWorldPoint(new Vector3(0 - cam.pixelWidth, cam.pixelHeight, cam.transform.position.z));
            // for all the fish in the pool check if in the bound
            for (int i = 0; i < _group.Count; i++)
            {
                var item = _group[i];
                if (item.gameObject.activeSelf && item.RunningState == ItemGameState.C_InWater)
                {
                    if (item.transform.position.x > screenBounds.x + 3)
                    {
                        // Reposition
                        var position = item.transform.position;
                        position = new Vector3(right.x  , position.y, position.z);
                        item.Respawn(position);
                    }                                            
                }
            }
            
            
        }

        public void AddBargainItem(BargainItemBaseCtrl itemBaseCtrl)
        {
            _group.Add(itemBaseCtrl);
        }

        public void StartSpawn()
        {
            isLoadedUp = true;
        }
        
        private void FixedUpdate()
        {
          SpawnFish();
        }
        
        /// <summary>
        ///  spawn fish every [round wait time]
        ///  randomly assign mass value
        /// </summary>
        private void SpawnFish()
        {
            if (!isLoadedUp) return;

            timerCounter += Time.deltaTime;
            if (timerCounter > roundWaitTime)
            {
                if (index < _group.Count)
                {
                  var spawnMass = Random.Range(0, massSet.Count);
                  _group[index++].WakeUp(massSet[spawnMass]);
                  massSet.RemoveAt(spawnMass);
                }
                else
                {
                    isLoadedUp = false;
                }
                timerCounter = 0;
            }
        }
    }
}
