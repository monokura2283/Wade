using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.Helpers
{
    public class DragRigidbodyHelper : MonoBehaviourSingleton<DragRigidbodyHelper>
    {
        public float forceAmount = 500;

        public Rigidbody selectedRigidbody;
        public Camera targetCamera;
        Vector3 originalScreenTargetPosition;
        Vector3 originalRigidbodyPos;
        float selectionDistance;

        private bool canMove = false;
        // Start is called before the first frame update
        void Start()
        {
            targetCamera = GetComponent<Camera>();
        }

        void Update()
        {
            if (!targetCamera)
                return;

            if (Input.GetMouseButtonDown(0))
            {
                //Check if we are hovering over Rigidbody, if so, select it
                var selectObject =  GetObjectFromMouseClick();
                selectedRigidbody = selectObject?.GetComponent<Rigidbody>();
            }
            if (Input.GetMouseButtonUp(0) && selectedRigidbody)
            {
                //Release selected Rigidbody if there any
                selectedRigidbody = null;
            }
        }

        void FixedUpdate()
        {
            if (selectedRigidbody && canMove)
            {
               DragAlongMouse(selectedRigidbody);
            }
        }

        void DragAlongMouse(Rigidbody dragbody)
        {
            Vector3 mousePositionOffset = 
                targetCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, selectionDistance)) - originalScreenTargetPosition;
            Vector3 dragVector = originalRigidbodyPos + mousePositionOffset - dragbody.transform.position;
            float maxDragVectorMagnitude = 1f;
            if (dragVector.magnitude > maxDragVectorMagnitude)
            {
                dragVector = dragVector.normalized * maxDragVectorMagnitude;
            }
            dragbody.velocity = dragVector * forceAmount * Time.fixedDeltaTime;
        }

        /// <summary>
        ///  raycast object from camera
        /// </summary>
        /// <returns></returns>
        public GameObject GetObjectFromMouseClick()
        {
            RaycastHit hitInfo = new RaycastHit();
            Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
            bool hit = Physics.Raycast(ray, out hitInfo);
            if (hit)
            {
                if (hitInfo.collider.gameObject)
                {
                    selectionDistance = Vector3.Distance(ray.origin, hitInfo.point);
                    originalScreenTargetPosition = targetCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, selectionDistance));
                    originalRigidbodyPos = hitInfo.collider.transform.position;
                    return hitInfo.collider.gameObject;
                }
            }
            return null;
        }
        
        public GameObject GetRigidbodyCharacter()
        {
            RaycastHit hitInfo = new RaycastHit();
            Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
            int layerMask = LayerMask.NameToLayer("Character");
            bool hit = Physics.Raycast(ray, out hitInfo,1000,layerMask);
            if (hit)
            {
                if (hitInfo.collider.gameObject.GetComponent<Rigidbody>())
                {
                    selectionDistance = Vector3.Distance(ray.origin, hitInfo.point);
                    originalScreenTargetPosition = targetCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, selectionDistance));
                    originalRigidbodyPos = hitInfo.collider.transform.position;
                    return hitInfo.collider.gameObject;
                }
            }

            return null;
        }

        public void SetMove(bool move)
        {
            canMove = move;
        }
    }
}
