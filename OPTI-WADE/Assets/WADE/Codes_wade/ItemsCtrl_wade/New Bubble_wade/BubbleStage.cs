using System;
using Lean.Touch;
using UnityEngine;
using WADE.Codes;

namespace WADE.Codes_wade.ItemsCtrl_wade.New_Bubble_wade
{
    public class BubbleStage : MonoBehaviour
    {
        private void OnEnable()
        {
            LeanTouch.OnFingerDown += OnFingerDown;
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
                    depressionItem.TouchBubble();
                }
            }
        }

        private void OnDisable()
        {
            LeanTouch.OnFingerDown -= OnFingerDown;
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