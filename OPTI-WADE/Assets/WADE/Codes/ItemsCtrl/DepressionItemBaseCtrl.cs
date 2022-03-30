using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using WADE.Codes.Boids;
using WADE.Codes.Character;
using WADE.Codes.Helpers;

namespace WADE.Codes.ItemsCtrl
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class DepressionItemBaseCtrl : MonoBehaviour
    {
        public LayerMask obstacleMask;
        [Header("运行时状态")] public ItemGameState itemRunningState = ItemGameState.D_Idle;
        private Rigidbody _rigidbody;
        private Collider _collider;
        [SerializeField] private GameObject bubbleExplosionParticle;
        [SerializeField] private GameObject bubbleBody;

        private float maxSpeed = 5;
        private float maxSteerForce = 8;
        private float floatingHeight = 0.56f;

        //cache
        public Vector3 velocity;
        public Vector3 position;
        public Vector3 forward;

        private Vector3 avoidDir;
        private Transform target;
        Transform cachedTransform;


        public Vector2 xRangeVector2 = new Vector2(-23.48f, -26.225f);
        public Vector2 YRangeVector2 = new Vector2(0, 1.62f);

        public UnityEvent<Vector3> OnScaleFinished = new UnityEvent<Vector3>();

        private float size = 1;
        private Vector3 originalScale;

        private float boundsRadius = .27f;
        private float collisionAvoidDst = 5;
        private bool isReady = false;
        
        private void Start()
        {
            cachedTransform = transform;
            forward = cachedTransform.forward;
            avoidDir = forward;
            itemRunningState = ItemGameState.D_WAKEUP;
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
            _rigidbody.isKinematic = true;

        }

        public void WakeUp(float scaleSize, Transform center, Vector2 xRange, Vector2 yRange, Action<float> callback)
        {
            Debug.Log($"[depression item scale {scaleSize}]");
            originalScale = Vector3.one * scaleSize;
            target = center;
            xRangeVector2 = xRange;
            YRangeVector2 = yRange;
            transform.DOScale(originalScale, 1).OnComplete(() =>
            {
                IdleReady(callback);
            });
        }



        private void IdleReady( Action<float> callback)
        {
            _collider.isTrigger = false;
            isReady = true;
            callback?.Invoke(GetColliderArea());
        }

        public void ToucheBubble()
        {
            if (size >= 1.4f)
            {
                size += 0.03f;
                transform.
                    DOScale(originalScale * size, 0.03f)
                    .OnComplete(Kill);
                var _ps = bubbleExplosionParticle.GetComponent<ParticleSystem>();
                var _ps_shape = _ps.shape;
                _ps_shape.radius = originalScale.x * size / 2f;
                bubbleExplosionParticle.gameObject.SetActive(true);
            }
            else
            {
                size += 0.2f;
                transform.DOScale(originalScale * size, 0.5f).SetEase(Ease.OutBack);
                OnScaleFinished.Invoke(transform.position);
            }
        }

        private void Kill()
        {
            var spawn = DepressionSpawner.Instance;
            spawn.RemoveItem(this);            
            Destroy(gameObject); 
        }
  
        public void UpdateMovement()
        {

            var up = YRangeVector2.x;
            var down = YRangeVector2.y;
            var left = xRangeVector2.x;
            var right = xRangeVector2.y;

            Vector3 acceleration = Vector3.zero;

            #region vertically

            // in center
            if ( position.y > up && position.y < down)
            {
                var dist = Mathf.Abs(position.y - up);
                Vector3 downForce =  SteerTowards(Vector3.down) * dist * dist * .2f;
                acceleration += downForce;
            }
            
            if ( position.x > left && position.x < right)
            {
            }
            
            // out bound 
            if (position.y < up )
            {
                var dist = Mathf.Abs(position.y - up);
                Vector3 downForce =  SteerTowards(Vector3.up) * dist * dist * 5f;
                acceleration += downForce;
            }

            if (position.y > down)
            {
                var dist = Mathf.Abs(position.y - down);
                Vector3 downForce =  SteerTowards(Vector3.down) * dist * dist * 5f;
                acceleration += downForce;
            }

            #endregion
            
            if (position.x < left)
            {
                velocity.x = 0;
            }

            if (position.x > right)
            {
                velocity.x = 0;
            }
            
            // handle collision
            if (IsHeadingForCollision())
            {
                Vector3 collisionAvoidDir = ObstacleRays();
                Vector3 collisionAvoidForce = SteerTowards (collisionAvoidDir) * .5f;
                acceleration += collisionAvoidForce;
            }

            velocity += acceleration * Time.fixedDeltaTime;

           
            float speed = velocity.magnitude;
            speed = Mathf.Clamp (speed, 0, 5);
            velocity = velocity.normalized * speed;
            cachedTransform.position += velocity * Time.fixedDeltaTime;
            position = cachedTransform.position;
        }

        bool IsHeadingForCollision()
        {
            RaycastHit hit;
            var colliders =
                Physics.OverlapSphere(_collider.bounds.center, _collider.bounds.size.x / 2f, obstacleMask.value);
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] != _collider)
                {
                    return true;
                }
            }

            return false;
        }

        Vector3 ObstacleRays()
        {
            Vector3[] rayDirections = BoidHelper.directions;

            for (int i = 1; i < rayDirections.Length; i++)
            {
                Vector3 dir = cachedTransform.TransformDirection(rayDirections[i]);
                var colliders = Physics.OverlapSphere(position + dir.normalized * (_collider.bounds.size.x / 2), 0.2f,
                    obstacleMask);
                if (colliders.Length <= 1)
                {
                    avoidDir = dir;
                    return dir;
                }
            }
            return Vector3.zero;
        }

        Vector3 SteerTowards(Vector3 vector)
        {
            Vector3 v = vector.normalized * maxSpeed - velocity;
            return Vector3.ClampMagnitude(v, maxSteerForce);
        }


        private void OnDrawGizmos()
        {
            return;
            Gizmos.color = IsHeadingForCollision() ? Color.grey : Color.blue;
            Gizmos.DrawWireSphere(_collider.bounds.center, _collider.bounds.size.x / 2f);
            Vector3[] rayDirections = BoidHelper.directions;
            for (int i = 0; i < rayDirections.Length; i++)
            {
                Vector3 dir = cachedTransform.TransformDirection(rayDirections[i]);
                Gizmos.color = Color.yellow;
                RaycastHit hit;
                Gizmos.DrawLine(position, position +dir.normalized * (_collider.bounds.size.x / 2) );
                // if (!Physics.SphereCast(position,0.1f,dir, out hit, (_collider.bounds.size.x / 2),obstacleMask))
                int maxColliders = 10;
                var collider = Physics.OverlapSphere(position + dir.normalized * (_collider.bounds.size.x / 2), 0.2f,
                    obstacleMask);
                if ( collider.Length > 1)
                {
                    Gizmos.color = Color.red;
                }
                else
                {
                    Gizmos.color = Color.green;
                }
                
                
                Gizmos.DrawWireSphere(position + dir.normalized * (_collider.bounds.size.x / 2) , 0.1f);
            }
            
            Gizmos.color = Color.black;
            Gizmos.DrawLine(position, position + avoidDir.normalized);
        }

        public float GetColliderArea()
        {
            var r = _collider.bounds.size.x / 2;
            return r * r * 3.14f;
        }
    }
}
