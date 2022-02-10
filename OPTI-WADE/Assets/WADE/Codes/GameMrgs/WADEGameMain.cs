using System;
using UnityEngine;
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
        private BaseGameStage currentStage = null;
        [SerializeField] private string currentStageName;
        
        private void Awake()
        {
            
        }

        private void Start()
        {
            InitializeScene();
        }


        private void Update()
        {
            if (currentStage != null)
            {
                currentStage.Update();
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
