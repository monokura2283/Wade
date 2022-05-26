using UnityEngine;

namespace WADE.Codes_wade.Character_wade
{
    public class FakeGravity : MonoBehaviour
    {
        Rigidbody rb;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            if (rb != null)
            {
                rb.AddForce(new Vector3(0,9.81f,0));
            }
        }
    }
}
