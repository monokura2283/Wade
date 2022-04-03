using UnityEngine;

namespace WADE.Codes_wade.ItemsCtrl_wade.BubbleTest_wade
{
    public class TestBubbleCharacter : MonoBehaviour
    {
        private float minHeight = 5.5f;

        private float maxHeight = 8.45f;
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        private void FixedUpdate()
        {
            var rb = GetComponent<Rigidbody>();
            rb.AddForce(0,-2,0);
            var v = rb.velocity;
            var pos = transform.position;
            if (pos.y < minHeight && rb.velocity.y<0)
            {
                v.y = 0;
                pos.y = minHeight;
                transform.position = pos;
            }
            if (pos.y > maxHeight&& rb.velocity.y>0)
            {
                v.y = 0;
                pos.y = maxHeight;
                transform.position = pos;
            }

        
            v.x *= 0.5f;//x damp
            rb.velocity = v;
        }
    
    
    }
}
