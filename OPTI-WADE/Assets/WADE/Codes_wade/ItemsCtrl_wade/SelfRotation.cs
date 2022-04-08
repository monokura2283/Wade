using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class SelfRotation : MonoBehaviour
    {
        public Vector3 rotationSpeed;
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            transform.Rotate(rotationSpeed*Time.deltaTime,Space.Self);
        }
    }
}

