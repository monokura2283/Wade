using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace WADE.Codes.Gameplay
{
    public class DenialGameLogicState:BasicLogicState
    {
       [SerializeField]
        private GameObject obstacles;
        public void InitializeObjects()
        {
           obstacles = Instantiate(Resources.Load<GameObject>("prefabs/DenialObstacles"));
        }
        public void CleanObjects()
        {
            if (obstacles != null)
            {
                Destroy(obstacles);
            }
        }

     
    }
}