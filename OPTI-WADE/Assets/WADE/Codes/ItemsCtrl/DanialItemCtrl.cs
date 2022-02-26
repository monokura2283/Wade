using System;
using UnityEngine;

namespace WADE.Codes.ItemsCtrl
{
    public class DanialItemCtrl : MonoBehaviour
    {
        public float clearY = -0.75f;
        public bool cleared = false;
        private void Update()
        {
            if (!cleared && transform.position.y < clearY)
            {
                cleared = true;
                GetComponent<Rigidbody>().velocity = -Vector3.up;
                GetComponent<Floater.Floater>().enabled = false;
                Invoke("CleanSelf",2);
            }
        }

        void CleanSelf()
        {
            Destroy(gameObject);
        }
    }
}
