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

        private Rigidbody rb;
        

        // Start is called before the first frame update
        void Start()
        {
            rb =   GetComponent<Rigidbody>();
        }

       

        private void FixedUpdate()
        {
            if (rb != null)
            {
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
                if (v.x<0)
                {
                    v.x = 0; //x damp
                }
                else
                {
                    v.x *= 0.3f;//x damp
                }
                
                rb.velocity = v;  
            }

 
        }




        private void OnTriggerStay(Collider other)
        {
            if (other.name == "LeftSoftWallForCharacter")
            {
                rb.AddForce(new Vector3(-3f,0,0));
            }
        }

        private void OnDisable()
        {
            rb.velocity = Vector3.zero;
            WADECharacterController.Instance.transform.DOMoveY(maxHeight, 0.5f);
        }
    }
}
