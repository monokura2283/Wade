using System;
using System.Collections;
using DG.Tweening;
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
            itemRunningState = ItemGameState.D_WAKEUP;
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
            _collider.isTrigger = true;
        }

        public void WakeUp(float radius)
        {
            Debug.Log($"[depression item scale {radius}]");
            gameObject.SetActive(true);
            transform.DOScale(Vector3.one * radius, 1);
        } 


        IEnumerator ActivateColliderUntil(float second)
        {
            yield return new WaitForSeconds(second);
            _collider.enabled = true;
        }


    }
}
