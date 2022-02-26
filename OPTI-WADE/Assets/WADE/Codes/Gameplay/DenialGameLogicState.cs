using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Gameplay
{
    public class DenialGameLogicState:BaseLogicState
    {
       [SerializeField]
        private List<DanialItemCtrl> _danialItemCtrls;

        public float midX = 0;
        
        public void InitializeObjects()
        {
        }
        public void CleanObjects()
        {
           
        }

     
    }
}