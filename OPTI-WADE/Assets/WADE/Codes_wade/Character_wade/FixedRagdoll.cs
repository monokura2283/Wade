using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WADE.Codes_wade.Character_wade
{
    public class FixedRagdoll : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }
        
        void FixedUpdate()
        {
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }
    }
}




