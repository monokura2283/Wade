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
        private void Awake()
        {
            
        }

        private void Start()
        {
            InitializeScene();
        }

        private void InitializeScene()
        {
            SceneMrg.Instance.LoadStageAsync(new DenialGameStage());
        }
    }
}
