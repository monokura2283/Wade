using Lean.Touch;
using UnityEngine;
using WADE.Codes_wade.InputMrg_wade;

namespace WADE.Codes.InputMrg
{
    public class InputFeedback : MonoBehaviour
    {
        public GameObject holdingVFXPrefab;
        private InputVFX currentholdingVFX;
        private float canvasDist = 1f;
        
    
        
        protected virtual void OnEnable()
        {
            // Hook into the events we need
            LeanTouch.OnFingerDown  += OnFingerDown;
            LeanTouch.OnFingerUp  += OnFingerUp;
        }

        private void OnFingerUp(LeanFinger obj)
        {
            if (currentholdingVFX != null)
            {
                currentholdingVFX.Disappear();
            }
        }

        protected virtual void OnDisable()
        {
            // Unhook the events
            LeanTouch.OnFingerDown  -= OnFingerDown;
            LeanTouch.OnFingerUp  += OnFingerUp;
        }

        private void OnFingerDown(LeanFinger finger)
        {
            {
                Vector3 screenPoint = finger.ScreenPosition;
                screenPoint.z = canvasDist; //distance of the plane from the camera
                var pos = WADEGameMain.Instance.wadeCamera.ScreenToWorldPoint(screenPoint);
                if (currentholdingVFX == null)
                {
                    currentholdingVFX = GameObject.Instantiate(holdingVFXPrefab, pos, Quaternion.identity).GetComponent<InputVFX>();
                    currentholdingVFX.transform.SetParent(WADEGameMain.Instance._instanceRoot.transform); 
                }
                else
                {
                    currentholdingVFX.transform.position = pos;
                    currentholdingVFX.Show();
                }
            }
          
        }
    
    }
}
