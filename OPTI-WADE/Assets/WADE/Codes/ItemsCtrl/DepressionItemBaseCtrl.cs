using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using WADE.Codes.Character;
using WADE.Codes.Helpers;

namespace WADE.Codes.ItemsCtrl
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class DepressionItemBaseCtrl : MonoBehaviour
    {
        [Header("运行时状态")]
        public ItemGameState itemRunningState = ItemGameState.D_Idle;
        private Rigidbody _rigidbody;
        private Collider _collider;
        [SerializeField] private GameObject bubbleExplosionParticle; 
        [SerializeField] private GameObject bubbleBody;

        private float maxSpeed = 5;
        private float maxSteerForce = 8;
        private float floatingHeight = 0.56f;

        //cache
        private Vector3 velocity;
        private Transform target;
        
        public UnityEvent<Vector3> OnScaleFinished = new UnityEvent<Vector3>();
        
        private float size = 1;
        private Vector3 originalScale;

        public Vector2 xRangeVector2 = new Vector2(-23.48f,-26.225f);
        public Vector2 YRangeVector2 = new Vector2(0,1.62f);
        private void Start()
        {
            itemRunningState = ItemGameState.D_WAKEUP;
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
            _rigidbody.isKinematic = true;
            xRangeVector2 = new Vector2(-23.48f,-26.225f);
            YRangeVector2 = new Vector2(0,1.62f);
            
        }

        public void WakeUp(float scaleSize, Transform center)
        {
            Debug.Log($"[depression item scale {scaleSize}]");
            originalScale = Vector3.one * scaleSize;
            target = center;
            gameObject.SetActive(true);
            transform.DOScale(originalScale, 1).OnComplete(IdleReady);
        }

        private void FixedUpdate()
        {
            UpdateMovement();
        }

        private void IdleReady()
        {
            _collider.isTrigger = false;
        }
        
        public void ToucheBubble()
        {
            if (size >= 1.4f)
            {
                size += 0.03f;
                transform.DOScale(originalScale * size, 0.03f).OnComplete(() =>
                {
                  Destroy(gameObject);
                });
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

        public void AddForce(Vector3 pos)
        {
            _rigidbody.AddForce(pos);
        }
      

        IEnumerator ActivateColliderUntil(float second)
        {
            yield return new WaitForSeconds(second);
            _collider.enabled = true;
        }

        private void UpdateMovement()
        {
            var up = YRangeVector2.x;
            var down = YRangeVector2.y;
            var left = xRangeVector2.x;
            var right = xRangeVector2.y;
            
           
            _rigidbody.AddForce(Vector3.left,ForceMode.VelocityChange);
            _rigidbody.AddForce(Vector3.right,ForceMode.VelocityChange);
            
            Vector3 acceleration = Vector3.zero;

            // // target 
            // if (target != null)
            // {
            //     Vector3 offsetToTarget = (target.position - transform.position);
            //      acceleration = SteerTowards(offsetToTarget);
            // }
            // acceleration.z = 0;
            // _rigidbody.velocity += acceleration * Time.fixedDeltaTime;
            //
            
       
            if ( transform.position.y > up && transform.position.y < down)
            {
                var dist = Mathf.Abs(transform.position.y - up);

                _rigidbody.MovePosition(transform.position + Vector3.down * (dist * dist) * Time.fixedDeltaTime);
                //   _rigidbody.AddForce(Vector3.down * weight,ForceMode.VelocityChange);
            }
            
            if (transform.position.y < up)
            {
                var vel = _rigidbody.velocity;
                vel.y = 0;
                _rigidbody.velocity = vel;
            }
            if (transform.position.x < left)
            {
                var vel = _rigidbody.velocity;
                vel.x = 0;
                _rigidbody.velocity = vel;
            } 
            if (transform.position.x > right)
            {
                var vel = _rigidbody.velocity;
                vel.x = 0;
                _rigidbody.velocity = vel;
            }
           

            // clamp velocity
            var speed = _rigidbody.velocity.magnitude;
            speed = Mathf.Clamp(speed, 0, 2);
            _rigidbody.velocity = _rigidbody.velocity.normalized * speed;
            
        }

        Vector3 SteerTowards (Vector3 vector) {
            Vector3 v = vector.normalized * maxSpeed - velocity;
            return Vector3.ClampMagnitude (v,maxSteerForce);
        }
    }
}
