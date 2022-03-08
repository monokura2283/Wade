using System;
using Cinemachine;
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

        private void Start()
        {
            _virtualCamera = GetComponent<CinemachineVirtualCamera>();
            _virtualCameraTransposer = _virtualCamera.GetCinemachineComponent<CinemachineTransposer>();
            
        }

        private void LateUpdate()
        {
            _virtualCameraTransposer.m_FollowOffset = new Vector3(5,(_virtualCamera.Follow.position.y - seaLevelY) * aimRatio,0.3f);
        }

        public void BindFollowTarget(Transform player)
        {
            _virtualCamera.Follow = player;
        }
    }
}
