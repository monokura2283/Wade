using UnityEngine;

namespace WADE.Codes.InputMrg
{
    public class InputFeedback : MonoBehaviour
    {

        public bool isHolding;
        public GameObject holdingVFXPrefab;

        private GameObject currentholdingVFX;

        private float canvasDist = 1f;
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            #region Standalone Inputs

            if (Input.GetMouseButtonDown(0))
            {
                isHolding = true;
                Vector3 screenPoint = Input.mousePosition;
                screenPoint.z = canvasDist; //distance of the plane from the camera
                currentholdingVFX = GameObject.Instantiate(holdingVFXPrefab, WADEGameMain.Instance.wadeCamera.ScreenToWorldPoint(screenPoint), Quaternion.identity);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                isHolding = false;
                if (currentholdingVFX != null)
                {
                    currentholdingVFX.GetComponent<InputVFX>().Disappear();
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
