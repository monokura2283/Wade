using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Gameplay
{
    public class DenialGameLogicState:BaseLogicState
    {
        [Header(" limits before clearing stage")]
        public float maxMoveInX = 0;

        [Header("back zone")] public Transform resetPivot;

        public Vector3 GetBackPosition()
        {
            return resetPivot.position;
        }

      
    }
}