using System;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.CameraMrg;
using WADE.Codes.Character;
using WADE.Codes.Core;
using WADE.Codes.Triggers;
using WADE.Codes_wade.Character_wade;

namespace WADE.Codes.InputMrg
{
    /// <summary>
    ///  Editor Simulation
    /// </summary>
    public class KeyboardInput:MonoBehaviourSingleton<KeyboardInput>
    {
        public List<Transform> testSpawnPosition = new List<Transform>();
        private bool isRight = true;
        private bool isColored = true;
        
        public int index = 0;
        private void Update()
        {
            if (!Application.isEditor) return;
            if (Input.GetKeyDown(KeyCode.Q))
            {
                WADECharacterController.Instance.transform.position = testSpawnPosition[index++].position;
                WADEGameMain.Instance.SwitchNext();
            }
            
            if (Input.GetKeyDown(KeyCode.B))
            {
                if (isRight)
                {
                    WADECharacterController.Instance.Mover.ChangeMoveDirection(MovementToward.Left);
                    VirtualCamCtrl.Instance.ChangeToLeftOffsetCamera();
                    isRight = false;
                }
                else
                {
                    WADECharacterController.Instance.Mover.ChangeMoveDirection(MovementToward.Right);
                    VirtualCamCtrl.Instance.ChangeToRightOffsetCamera();
                    isRight = true;
                }
                
            }

            if (Input.GetKeyDown(KeyCode.C))
            {
                GameObject.Find("E_ChangeColor").GetComponent<ChangeColorEvent>().ChangeColor(isColored = !isColored);
            }
            
            if (Input.GetKeyDown(KeyCode.P))
            {
                ScreenCapture.CaptureScreenshot("wade_screenshot_0.png",2);
            }
        }
    }
}