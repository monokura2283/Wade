using System;
using UnityEngine;
using WADE.Codes.CameraMrg;
using WADE.Codes.Core;
using WADE.Codes.GameMrgs;
using WADE.Codes.Gameplay;

namespace WADE.Codes
{
    
    /// <summary>
    ///  game main controller logic
    /// </summary>
    public class WADEGameMain:MonoBehaviourSingleton<WADEGameMain>
    {
        public BaseGameStage currentStage = null;
        public bool isTest;
        public bool characterInteractable = true;
        public WADECharacterController _wadeCharacterController;
        
        [SerializeField] private string currentStageName;
        public GameplaySetting _setting;
        public GameObject draggingObject = null;
        public Camera wadeCamera;
        
        private void Start()
        {
            if(!isTest)
                InitializeScene();
        }


        private void Update()
        {
            if (currentStage != null)
            {
                currentStage.Update();
            }
        }

        private void LateUpdate()
        {
            if (currentStage != null)
            {
                currentStage.LateUpdate();
            }
        }

        private void FixedUpdate()
        {
            if (currentStage != null)
            {
                currentStage.LateUpdate();
            }
        }

        private void InitializeScene()
        {
            SwitchStage(new DenialGameStage());
            SceneMrg.Instance.LoadStageAsync(currentStage);
        }

        public void SwitchStage(BaseGameStage gameStage)
        {
            currentStage = gameStage;
            currentStageName = gameStage.StageName;
        }

        public void SwitchNext()
        {
            currentStage?.SwitchNext();
        }
    }
}
