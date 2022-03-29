using UnityEngine;

namespace WADE.Codes.ItemsCtrl.Accept
{
    public class AcceptanceBodyFloating : MonoBehaviour
    {
        private float oriY;
        private float oriX;

        public float amplitude = 0.2f;

        public float speed = 0.5f;
        // Start is called before the first frame update
        void Start()
        {
            oriY = transform.position.y;
            oriX = transform.position.x;
        }

        // Update is called once per frame
        void Update()
        {
            transform.position = new Vector3(oriX + amplitude * Mathf.Sin(speed * 0.73f * Time.time), oriY + amplitude * Mathf.Sin(speed * Time.time), transform.position.z);
        }
    }
}
