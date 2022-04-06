using UnityEngine;
using WADE.Codes_wade.InputMrg_wade;

namespace WADE.Codes.InputMrg
{
    public class InputFeedback : MonoBehaviour
    {
        public bool isHolding;
        public GameObject holdingVFXPrefab;
        private InputVFX currentholdingVFX;
        private float canvasDist = 1f;
        

        // Update is called once per frame
        void Update()
        {
            #region Standalone Inputs

            if (Input.GetMouseButtonDown(0))
            {
                isHolding = true;
                Vector3 screenPoint = Input.mousePosition;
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
            else if (Input.GetMouseButtonUp(0))
            {
                isHolding = false;
                if (currentholdingVFX != null)
                {
                    currentholdingVFX.Disappear();
                }
            }

            #endregion
        
            #region Touch Input
            if (Input.touchCount > 0)
            {
                if (Input.touches[0].phase == TouchPhase.Began)
                {
                    isHolding = true;
                }else if (Input.touches[0].phase == TouchPhase.Ended || Input.touches[0].phase == TouchPhase.Canceled)
                {
                    isHolding = false;
                }
            }
            #endregion
        }
    }
}
