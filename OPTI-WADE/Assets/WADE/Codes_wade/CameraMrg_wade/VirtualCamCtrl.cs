using System;
using Cinemachine;
using DG.Tweening;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.CameraMrg
{
    public class VirtualCamCtrl : MonoBehaviourSingleton<VirtualCamCtrl>
    {
        private CinemachineVirtualCamera _virtualCamera;
        private CinemachineTransposer _virtualCameraTransposer;
        private float aimRatio = 0.7f;
        private float seaLevelY = -0.2f;

        [SerializeField]
        private float offsetX = 5f;
        [SerializeField]
        private float offsetY = 1f;
        [SerializeField]
        private float offsetZ = 0.3f;
        
        

        private void Awake()
        {
            _virtualCamera = GetComponent<CinemachineVirtualCamera>();
            _virtualCameraTransposer = _virtualCamera.GetCinemachineComponent<CinemachineTransposer>();
        }

        private void LateUpdate()
        {
            offsetY = (_virtualCamera.Follow.position.y - seaLevelY) * aimRatio;
            _virtualCameraTransposer.m_FollowOffset = new Vector3(offsetX,offsetY,offsetZ);
        }

        public void BindFollowTarget(Transform player)
        {
            _virtualCamera.Follow = player;
        }

        public void ChangeToRightOffsetCamera()
        {
            DOTween.To(() => offsetZ, x => offsetZ = x, -1.9f, 2f).SetEase(Ease.InOutQuad);
            transform.DOLocalRotate(new Vector3(0,-25f,180f),2f).SetEase(Ease.InOutQuad);
        }
        
        public void ChangeToLeftOffsetCamera()
        {
            DOTween.To(() => offsetZ, x => offsetZ = x, -2.7f, 2f).SetEase(Ease.InOutQuad);
            transform.DOLocalRotate(new Vector3(0,-25f,180f),2f).SetEase(Ease.InOutQuad);
        }
        
        public void ChangeToCenterCamera()
        {
            DOTween.To(() => offsetZ, x => offsetZ = x, 0f, 2f).SetEase(Ease.InOutQuad);
            transform.DOLocalRotate(new Vector3(0,0f,180f),2f).SetEase(Ease.InOutQuad);
        }
        
        public void ChangeToHandCamera()
        {
            DOTween.To(() => offsetZ, x => offsetZ = x, -2.05f, 2f).SetEase(Ease.InOutQuad);
            transform.DOLocalRotate(new Vector3(0,-25f,180f),2f).SetEase(Ease.InOutQuad);
        }
    }
}
