using System;
using UnityEngine;

namespace WADE.Codes.Floater
{
    [RequireComponent(typeof(Rigidbody))]
    public class Floater : MonoBehaviour
    {
        public Rigidbody rigidbody;
        public float depthBeforeSubmerged = 1f;
        public float displacementAmount = 3f;
        public int floaterCount = 1;
        public float waterDrag = 0.99f;
        public float waterAngularDrag  = 0.5f;
        private bool isSleep = false;
        [SerializeField]
        private bool isRelative;
        [SerializeField]
        private float floatingHeight = 0;
        
        private Vector3 customG = new Vector3(0,9.81f,0);
        
        private void Start()
        {
            rigidbody = GetComponent<Rigidbody>();
            if (isRelative)
            {
                floatingHeight = transform.position.y;
            }
        }

        private void FixedUpdate()
        {
            if (isSleep)
            {
                return;
            }
            
            rigidbody.AddForceAtPosition(-customG / floaterCount ,transform.position,ForceMode.Acceleration);
            
            if (transform.position.y < floatingHeight)
            {
                float displacementMultiplier =
                    Mathf.Clamp01(-(transform.position.y - floatingHeight) / depthBeforeSubmerged) * displacementAmount ;
                rigidbody.AddForceAtPosition(new Vector3(0f, Mathf.Abs(customG.y) * displacementMultiplier, 0), transform.position,ForceMode.Acceleration);
                
                rigidbody.AddForce(displacementMultiplier * -rigidbody.velocity * waterDrag * Time.fixedDeltaTime, ForceMode.VelocityChange);
                // rigidbody.AddForce(displacementMultiplier * -rigidbody.angularVelocity * waterAngularDrag * Time.fixedDeltaTime, ForceMode.VelocityChange);
            }
        }

        public void Sleep()
        {
            isSleep = true;
        }

        public void Wake()
        {
            isSleep = false;
        }
    }
}
