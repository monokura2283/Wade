using UnityEngine;
using WADE.Codes;

namespace WADE.Codes_wade.ItemsCtrl_wade.New_Bubble_wade
{
    public class BubbleStage : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                //Check if we are hovering over Rigidbody, if so, select it
                var selectObject =   GetObjectFromMouseClick();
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
        }
    
        public GameObject GetObjectFromMouseClick()
        {
            RaycastHit hitInfo = new RaycastHit();
            Ray ray = WADEGameMain.Instance.wadeCamera.ScreenPointToRay(Input.mousePosition);
            bool hit = Physics.Raycast(ray, out hitInfo);
            if (hit)
            {
                if (hitInfo.collider.gameObject)
                {
                    var selectionDistance = Vector3.Distance(ray.origin, hitInfo.point);
                    var originalScreenTargetPosition = WADEGameMain.Instance.wadeCamera.
                        ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, selectionDistance));
                    var originalRigidbodyPos = hitInfo.collider.transform.position;
                    return hitInfo.collider.gameObject;
                }
            }
            return null;
        }


    }
}