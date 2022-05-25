using System.Collections.Generic;
using Lean.Touch;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes_wade.Helpers_wade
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
                    DragAlongMouse(_dragbodies[i]);
                }                
            }
        }

        void DragAlongMouse(Dragbody dragbody)
        {
            var rigid = dragbody.rigidbody;
            if (rigid == null)
            {
                dragbody.needRemove = true;
                return;
            }
            
            Vector3 mousePositionOffset = 
                targetCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, selectionDistance)) - originalScreenTargetPosition;
            Vector3 dragVector = originalRigidbodyPos + mousePositionOffset - rigid.transform.position;
            float maxDragVectorMagnitude = 1f;
            if (dragVector.magnitude > maxDragVectorMagnitude)
            {
                dragVector = dragVector.normalized * maxDragVectorMagnitude;
            }
            dragbody.velocity = dragVector * dragbody.forceAmount * Time.fixedDeltaTime;
        }

        /// <summary>
        ///  raycast object from camera
        /// </summary>
        /// <returns></returns>
        public GameObject GetObjectFromMouseClick(LeanFinger finger)
        {
            RaycastHit hitInfo = new RaycastHit();
            Ray ray = targetCamera.ScreenPointToRay(finger.ScreenPosition);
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
        
        public void DragRigidbody(Dragbody dragbody, bool move)
        {
            if(dragbody == null) return;
            dragbody.needRemove = false;
            dragbody.moveable = true;
            if (!_dictionary.ContainsKey(dragbody.rigidbody))
            {
                _dictionary[dragbody.rigidbody] = dragbody;
                _dragbodies.Add(_dictionary[dragbody.rigidbody]);
            }
            _dictionary[dragbody.rigidbody].moveable = move;
        }
        public void RemoveRigidbody(Rigidbody rigidbody)
        {
            if (_dictionary.ContainsKey(rigidbody))
            {
                _dictionary[rigidbody].needRemove = true;
                _dictionary.Remove(rigidbody);
            }
        }
    }

    public class Dragbody
    {
        public Rigidbody rigidbody;
        public bool moveable;
        public bool needRemove = false;
        public float forceAmount = 100;
        public Vector3 velocity;

        public Dragbody(Rigidbody rigidbody, bool isMove = true)
        {
            this.rigidbody = rigidbody;
            moveable = isMove;
            needRemove = false;
        }

        public void SetForceAmount(float amount)
        {
            forceAmount = amount;
        }
    }
}
