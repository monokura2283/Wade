using System;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.InputMrg
{
    /// <summary>
    ///  Editor Simulation
    /// </summary>
    public class KeyboardInput:MonoBehaviourSingleton<KeyboardInput>
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                WADEGameMain.Instance.SwitchNext();
            }
        }
    }
}