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

        private void FixedUpdate()
        {
            rigidbody.AddForceAtPosition(Physics.gravity / floaterCount ,transform.position,ForceMode.Acceleration);
            
            if (transform.position.y < 0f)
            {
                float displacementMultiplier =
                    Mathf.Clamp01(-transform.position.y / depthBeforeSubmerged) * displacementAmount;
                rigidbody.AddForceAtPosition(new Vector3(0f, Mathf.Abs(Physics.gravity.y) * displacementMultiplier, 0), transform.position,ForceMode.Acceleration);
                
                rigidbody.AddForce(displacementMultiplier * -rigidbody.velocity * waterDrag * Time.fixedDeltaTime, ForceMode.VelocityChange);
                // rigidbody.AddForce(displacementMultiplier * -rigidbody.angularVelocity * waterAngularDrag * Time.fixedDeltaTime, ForceMode.VelocityChange);
            }
        }
    }
}
