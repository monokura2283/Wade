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
            currentStage = new DenialGameStage();
            SceneMrg.Instance.LoadStageAsync(currentStage);
        }
        
       
    }
}
