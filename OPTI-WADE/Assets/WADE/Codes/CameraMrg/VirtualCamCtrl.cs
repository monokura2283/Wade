using System;
using Cinemachine;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.CameraMrg
{
    public class VirtualCamCtrl : MonoBehaviourSingleton<VirtualCamCtrl>
    {
        private CinemachineVirtualCamera _virtualCamera;

        private void Start()
        {
            _virtualCamera = GetComponent<CinemachineVirtualCamera>();
        }

        public void BindFollowTarget(Transform player)
        {
            _virtualCamera.Follow = player;
        }
    }
}
