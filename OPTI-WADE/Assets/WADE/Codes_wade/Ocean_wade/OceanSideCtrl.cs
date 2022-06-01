using UnityEngine;

namespace WADE.Codes_wade.Ocean_wade
{
    public class OceanSideCtrl : MonoBehaviour
    {
        public Camera mainCam;

        public float zOffset = 2f;
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            var pos = transform.position;
            pos.x = mainCam.transform.position.x + zOffset;
            transform.position = pos;
        }
    }
}
