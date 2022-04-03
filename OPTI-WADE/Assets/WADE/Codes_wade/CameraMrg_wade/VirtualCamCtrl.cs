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

        private float offsetX = 5f;
        private float offsetY = 1f;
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
            DOTween.To(() => offsetZ, x => offsetZ = x, 0.3f, 2f).SetEase(Ease.InOutQuad);
        }
        
        public void ChangeToLeftOffsetCamera()
        {
            DOTween.To(() => offsetZ, x => offsetZ = x, -0.3f, 2f).SetEase(Ease.InOutQuad);
        }
        
        public void ChangeToCenterCamera()
        {
            DOTween.To(() => offsetZ, x => offsetZ = x, 0f, 2f).SetEase(Ease.InOutQuad);
        }
    }
}
