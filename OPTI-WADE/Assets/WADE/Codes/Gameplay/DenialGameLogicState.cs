using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.ItemsCtrl;
using WADE.Codes.Triggers.WallTriggers;

namespace WADE.Codes.Gameplay
{
    /// <summary>
    ///  in level collection 
    /// </summary>
    public class DenialGameLogicState:BaseLogicState
    {
        [SerializeField] private FogStopTrigger clearFogStopTrigger;
    }
}