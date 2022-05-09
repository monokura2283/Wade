using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WADE.Codes.VFX
{
    public class BuoySelfSwing : MonoBehaviour
    {
        public float swingPosIntensity = 0.1f;
        public float swingRotIntensity = 5f;
    
        private Vector3 oriPos;

        private Vector3 oriRot;

        private float timePosCount = 0;
        private float timePosStep = 2f;
        private float timeRotCount = 0;
        private float timeRotStep = 2f;

        // Start is called before the first frame update
        void Start()
        {
            oriPos = transform.position;
            oriRot = transform.rotation.eulerAngles;
            timePosCount = transform.position.x*5f;
            timeRotCount = transform.position.x*5f;
        }

        // Update is called once per frame
        void Update()
        {
            transform.position = new Vector3(transform.position.x, -Mathf.Cos(timePosCount)*swingPosIntensity+oriPos.y, transform.position.z);
            transform.rotation = Quaternion.Euler(transform.rotation.x, transform.rotation.y, Mathf.Sin(timeRotCount)*swingRotIntensity + oriRot.z);
            timePosCount += timePosStep*Time.deltaTime;
            timeRotCount += timeRotStep*Time.deltaTime;
        }
    }

}
