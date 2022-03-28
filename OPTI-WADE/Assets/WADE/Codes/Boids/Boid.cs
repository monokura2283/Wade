using UnityEngine;

namespace WADE.Codes.Boids
{
    public class Boid : MonoBehaviour
    {
        BoidSettings settings;
        
        // State
        [HideInInspector]
        public Vector3 position;
        [HideInInspector]
        public Vector3 forward;
        Vector3 velocity;
        
        
        // To update:
        Vector3 acceleration;
        [HideInInspector]
        public Vector3 avgFlockHeading;
        [HideInInspector]
        public Vector3 avgAvoidanceHeading;
        [HideInInspector]
        public Vector3 centreOfFlockmates;
        [HideInInspector]
        public int numPerceivedFlockmates;
        
        // Cached
        Material material;
        Transform cachedTransform;
        Transform target;
        
        
        void Awake () {
            material = transform.GetComponentInChildren<MeshRenderer> ().material;
            cachedTransform = transform;
        }

        public void Initialize (BoidSettings settings, Transform target) {
            this.target = target;
            this.settings = settings;

            position = cachedTransform.position;
            forward = cachedTransform.forward;

            float startSpeed = (settings.minSpeed + settings.maxSpeed) / 2;
            velocity = transform.forward * startSpeed;
        }
    }

  
}
