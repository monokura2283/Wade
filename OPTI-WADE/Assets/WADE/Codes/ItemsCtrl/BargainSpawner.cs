using System;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using WADE.Codes.CameraMrg;
using WADE.Codes.Core;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

namespace WADE.Codes.ItemsCtrl
{
    public class BargainSpawner : MonoBehaviourSingleton<BargainSpawner>
    {
        private List<BargainItemBaseCtrl> _group = new List<BargainItemBaseCtrl>();
        private float timerCounter = 0;
        private int index = 0;

        // 屏幕区域
        private Vector2 screenBounds;
        private Camera _wadeCamera;

        public Vector2 ScreenBounds => screenBounds;
        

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
            Debug.Log($" right: {right}");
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


        private void LateUpdate()
        {
          
        }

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
