using System.Collections.Generic;
using Forrest.Codes.Util.MessageManager;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.Helpers
{
    public class DragRigidbodyHelper : MonoBehaviourSingleton<DragRigidbodyHelper>
    {
        public float forceAmount = 500;
        public Camera targetCamera;
        Vector3 originalScreenTargetPosition;
        Vector3 originalRigidbodyPos;
        float selectionDistance;

        private bool canMove = false;
        // Start is called before the first frame update
        private Dictionary<Rigidbody, Dragbody> _dictionary = new Dictionary<Rigidbody, Dragbody>();
        private List<Dragbody> _dragbodies = new List<Dragbody>();

        void Start()
        {
            targetCamera = GetComponent<Camera>();
        }

        void FixedUpdate()
        {
            if(!targetCamera) return;
            
            _dragbodies.RemoveAll(a => a.needRemove);

            for (int i = 0; i < _dragbodies.Count; i++)
            {
                if (_dragbodies[i].moveable && !_dragbodies[i].needRemove)
                {
                    DragAlongMouse(_dragbodies[i].rigidbody);
                }                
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
                    originalScreenTargetPosition = targetCamera.
                        ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, selectionDistance));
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


        public void DragRigidbody(Rigidbody rigidbody, bool move)
        {
            if (!_dictionary.ContainsKey(rigidbody))
            {
                _dictionary[rigidbody] = new Dragbody(rigidbody, move);
            }
            _dictionary[rigidbody].moveable = move;
        }
        public void RemoveRigidbody(Rigidbody rigidbody)
        {
            if (_dictionary.ContainsKey(rigidbody))
            {
                _dictionary[rigidbody].needRemove = true;
            }
        }
    }

    public class Dragbody
    {
        public Rigidbody rigidbody;
        public bool moveable;
        public bool needRemove;

        public Dragbody(Rigidbody rigidbody, bool isMove)
        {
            this.rigidbody = rigidbody;
            moveable = isMove;
            needRemove = false;
        }
    }
}
