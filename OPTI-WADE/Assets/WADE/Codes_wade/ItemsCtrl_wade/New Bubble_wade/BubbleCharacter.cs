using System;
using DG.Tweening;
using UnityEngine;
using WADE.Codes.Character;

namespace WADE.Codes_wade.ItemsCtrl_wade.New_Bubble_wade
{
    public class BubbleCharacter : MonoBehaviour
    {
        private float maxHeight = 0.5f;

        private float minHeight = 0f;
        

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
            rb.AddForce(0,0.5f,0);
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

        
            v.x *= 0.6f;//x damp
            rb.velocity = v;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.name == "LeftSoftWallForCharacter")
            {
                var rb = GetComponent<Rigidbody>();
                rb.AddForce(new Vector3(-30f,0,0));
            }
        }

        private void OnDisable()
        {
            GetComponent<Rigidbody>().velocity = Vector3.zero;
            WADECharacterController.Instance.transform.DOMoveY(maxHeight, 0.5f);
        }
    }
}
