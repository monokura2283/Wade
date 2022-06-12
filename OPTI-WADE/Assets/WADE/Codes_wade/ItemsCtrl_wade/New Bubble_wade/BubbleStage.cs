using System;
using Lean.Touch;
using UnityEngine;
using WADE.Codes;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;

namespace WADE.Codes_wade.ItemsCtrl_wade.New_Bubble_wade
{
    public class BubbleStage : MonoBehaviour
    {
        #region component
        private readonly SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        private WADECharacterController _player;
        #endregion
        
        #region variables
        private Rigidbody selectedRigidbody;
        #endregion
        
        private void OnEnable()
        {
            _gameMain = WADEGameMain.Instance;
            _player = _gameMain.WadeCharacterController;
            LeanTouch.OnFingerDown += OnFingerDown;
            LeanTouch.OnFingerUp  += OnFingerUp;

        }

        private void OnFingerDown(LeanFinger obj)
        {
            var selectObject =   GetObjectFromMouseClick(obj);
            var selectedRigidbody = selectObject?.GetComponent<Rigidbody>();
            if (selectedRigidbody)
            {
                var depressionItem = selectedRigidbody.GetComponent<BubbleItemBase>();
                if (depressionItem != null ) 
                {
                    _player.CanManualMove = false;      
                    depressionItem.TouchBubble();
                }
            }
        }
        
        private void OnFingerUp(LeanFinger obj)
        {
            if (selectedRigidbody)                 
            {                                      
                selectedRigidbody = null;          
            }                                      
            _player.CanManualMove = true;          
        }

        private void OnDisable()
        {
            LeanTouch.OnFingerDown -= OnFingerDown;
            LeanTouch.OnFingerUp  -= OnFingerUp;
        }

    
        public GameObject GetObjectFromMouseClick(LeanFinger obj)
        {
            RaycastHit hitInfo = new RaycastHit();
            
            Ray ray = WADEGameMain.Instance.wadeCamera.ScreenPointToRay(obj.ScreenPosition);
            bool hit = Physics.Raycast(ray, out hitInfo);
            if (hit)
            {
                if (hitInfo.collider.gameObject)
                {
                    return hitInfo.collider.gameObject;
                }
            }
            return null;
        }
    }
}