using UnityEngine;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class AngerItemShatterred : MonoBehaviour
    {
        [SerializeField] private float explosionForce = 20f;
        [SerializeField] private float explosionRadius = 3f;
        [SerializeField] private float clearPosY = -5f;
    
        // Start is called before the first frame update
        void Start()
        {
            foreach (var shatterredRigidBody in GetComponentsInChildren<Rigidbody>())
            {
                shatterredRigidBody.AddExplosionForce(explosionForce, transform.position,explosionRadius);
            }
        
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            foreach (var shatterredRigidBody in GetComponentsInChildren<Rigidbody>())
            {
                shatterredRigidBody.AddForce(new Vector3(0,-2f,0));
                if (shatterredRigidBody.transform.position.y < clearPosY)
                {
                    GameObject.Destroy(shatterredRigidBody.gameObject);
                }
            }

            if (transform.childCount == 0)
            {
                GameObject.Destroy(gameObject);
            }
        }
    }
}
