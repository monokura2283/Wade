using UnityEngine;
using WADE.Codes.Boids;

namespace WADE.Codes.Gameplay.BubbleMovement
{
    public class BubbleBoid : MonoBehaviour
    {
        private BoidSettings _settings;
        // State
        [HideInInspector] public Vector3 position;
        [HideInInspector] public Vector3 forward;
        [HideInInspector] public float size;
        private Vector3 velocity;

        public Vector3 avgFlockHeading { get; set; }
        public Vector3 centreOfFlockmates { get; set; }
        public Vector3 avgAvoidanceHeading { get; set; }
        public int numPerceivedFlockmates { get; set; }

        Transform cachedTransform;
        Transform target;

        private bool isLoaded = false;

        public void WakeUp(BoidSettings settings)
        {
            this._settings = settings;
            
            position = cachedTransform.position;
            forward = cachedTransform.forward;
           
            float startSpeed = (settings.minSpeed + settings.maxSpeed) / 2;
            velocity = transform.forward * startSpeed;
        }
        
        public void UpdateBoid()
        {
            Vector3 acceleration = Vector3.zero;
            
            if (target != null) {
                Vector3 offsetToTarget = (target.position - position);
                acceleration = SteerTowards (offsetToTarget) * _settings.targetWeight;
            }

            acceleration.z = 0;
            velocity += acceleration * Time.deltaTime;
            float speed = velocity.magnitude;
            Vector3 dir = velocity / speed;
            speed = Mathf.Clamp (speed, _settings.minSpeed, _settings.maxSpeed);
            velocity = dir * speed;

            cachedTransform.position += velocity * Time.deltaTime;
            cachedTransform.forward = dir;
            position = cachedTransform.position;
            forward = dir;
        }
        
        bool IsHeadingForCollision () {
            RaycastHit hit;
            if (Physics.SphereCast (position, _settings.boundsRadius, forward, out hit, _settings.collisionAvoidDst, _settings.obstacleMask)) {
                return true;
            } else { }
            return false;
        }
        
        Vector3 ObstacleRays () {
            Vector3[] rayDirections = BoidHelper.directions;

            for (int i = 0; i < rayDirections.Length; i++) {
                Vector3 dir = cachedTransform.TransformDirection (rayDirections[i]);
                Ray ray = new Ray (position, dir);
                if (!Physics.SphereCast (ray, _settings.boundsRadius, _settings.collisionAvoidDst, _settings.obstacleMask)) {
                    return dir;
                }
            }

            return forward;
        }
        
        
        Vector3 SteerTowards (Vector3 vector) {
            Vector3 v = vector.normalized * _settings.maxSpeed - velocity;
            return Vector3.ClampMagnitude (v, _settings.maxSteerForce);
        }
    }
}