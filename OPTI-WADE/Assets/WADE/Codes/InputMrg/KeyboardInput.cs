using System;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.Core;

namespace WADE.Codes.InputMrg
{
    /// <summary>
    ///  Editor Simulation
    /// </summary>
    public class KeyboardInput:MonoBehaviourSingleton<KeyboardInput>
    {
        public List<Transform> testSpawnPosition = new List<Transform>();

        public int index = 0;
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                WADECharacterController.Instance.transform.position = testSpawnPosition[index++].position;
                WADEGameMain.Instance.SwitchNext();
            }
        }
    }
}