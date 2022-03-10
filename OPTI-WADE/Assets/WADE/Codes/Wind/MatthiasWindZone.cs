using System.Collections.Generic;
using UnityEngine;

namespace WADE.Codes.Wind
{
    public class MatthiasWindZone : MonoBehaviour
    {
        List<Rigidbody> RigidbodiesInWindZoneList = new List<Rigidbody>();
        public bool isExcludeCharacter = true;
        public Vector3 windDirection = Vector3.right;
        public float windStrength = 5;
        private Rigidbody characterRigidbody = null;
        
        private void OnTriggerEnter(Collider col)
        {
            Rigidbody objectRigid = col.gameObject.GetComponent<Rigidbody>();
            if(objectRigid != null)
                RigidbodiesInWindZoneList.Add(objectRigid);
        }

        private void OnTriggerExit(Collider col)
        {
            Rigidbody objectRigid = col.gameObject.GetComponent<Rigidbody>();
            if (objectRigid != null)
                RigidbodiesInWindZoneList.Remove(objectRigid);
        }

        private void FixedUpdate()
        {
            if (characterRigidbody == null && WADEGameMain.Instance._wadeCharacterController != null)
            {
                characterRigidbody = WADEGameMain.Instance._wadeCharacterController.GetComponent<Rigidbody>();
            }
            
            if(RigidbodiesInWindZoneList.Count > 0) {
                foreach (Rigidbody rigid in RigidbodiesInWindZoneList)
                {
                    if (rigid == characterRigidbody  && isExcludeCharacter)
                    {
                        continue;
                    }
                    rigid.AddForce(windDirection * windStrength);
                }
            }
        }
    }
}
