using System;
using System.Collections;
using UnityEngine;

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

        private void Start()
        {
            itemRunningState = ItemGameState.D_Idle;
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
        }


        public void FloatUp()
        {
            StartCoroutine(ActivateColliderUntil(1));
            itemRunningState = ItemGameState.D_FloatingUp;
            
        }


        private void FixedUpdate()
        {
            if (itemRunningState == ItemGameState.D_FloatingUp)
            {
                _rigidbody.AddForce(Physics.gravity*0.1f);
            }
        }

        IEnumerator ActivateColliderUntil(float second)
        {
            yield return new WaitForSeconds(second);
            _collider.enabled = true;
        }


    }
}
