using System.Collections.Generic;
using UnityEngine;
using WADE.Codes;
using WADE.Codes.Character;
using WADE.Codes.Core;
using Random = UnityEngine.Random;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

namespace WADE.Codes_wade.ItemsCtrl_wade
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

        private BargainBalance _balance;
        private WADECharacterController _player;
        private void Update()
        {
            CheckBounds();
        }

        
        
        /// <summary>
        ///  determine if feather in any hand
        /// </summary>
        void CheckInHandRange()
        {
            for (int i = 0; i < _group.Count; i++)
            {
                var item = _group[i];
                if (item.gameObject.activeSelf)
                {
                    var inHand = _balance.IsInAnyHand(item.transform.position);
                    if (inHand)
                    {
                        item.BeenCaught(inHand);
                    }
                }
            }
            
        }
        
        
        /// <summary>
        ///  determine if fish out of screen
        /// </summary>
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
                if (item.gameObject.activeSelf)
                {
                    // move out of screen
                    if (item.transform.position.x > screenBounds.x + 3)
                    {
                        item.Respawn();
                    }
                }

                if (item.transform.position.y > 1.7f || item.transform.position.y < - 2) 
                {
                    item.Respawn();
                }
            }
            
            
        }

        public void AddBargainItem(BargainItemBaseCtrl itemBaseCtrl)
        {
            _group.Add(itemBaseCtrl);
        }

        public void StartSpawn()
        {
            if (_balance == null)
            {
                _balance = FindObjectOfType<BargainBalance>();
                _balance.BindEvent();
            }
            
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
                  _group[index++].WakeUp(_balance,-1);
                }
                else
                {
                    isLoadedUp = false;
                }
                timerCounter = 0;
            }
        }
        
        
        public bool IsAllCleared()
        {
            return _balance.IsBalanced();
        }
    }
}
