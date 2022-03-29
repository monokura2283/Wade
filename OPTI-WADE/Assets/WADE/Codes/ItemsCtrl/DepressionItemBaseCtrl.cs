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
        
        //cache
        private Vector3 velocity;
        private Transform target;
        
        public UnityEvent<Vector3> OnScaleFinished = new UnityEvent<Vector3>();
        
        private float size = 1;
        private Vector3 originalScale;
        private void Start()
        {
            itemRunningState = ItemGameState.D_WAKEUP;
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
        }

        public void WakeUp(float scaleSize)
        {
            Debug.Log($"[depression item scale {scaleSize}]");
            originalScale = Vector3.one * scaleSize;
            gameObject.SetActive(true);
            transform.DOScale(originalScale, 1).OnComplete(IdleReady);
        }

        private void FixedUpdate()
        {
          
          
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
            Vector3 acceleration = Vector3.zero;

            // target 
            if (target != null)
            {
                Vector3 offsetToTarget = (target.position - transform.position);
                 acceleration = SteerTowards(offsetToTarget);
            }
            acceleration.z = 0;
            _rigidbody.velocity += acceleration * Time.fixedDeltaTime;
            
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
