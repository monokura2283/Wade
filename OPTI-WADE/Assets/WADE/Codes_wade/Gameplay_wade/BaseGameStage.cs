using UnityEngine;
using UnityEngine.Events;
using WADE.Codes_wade.Gameplay_wade;

namespace WADE.Codes.Gameplay
{
    public class BaseGameStage
    {
        protected string _sceneName;
        protected string _stageName;
        public string SceneName => _sceneName;
        public string StageName => _stageName;
        private GameplaySetting _setting = null;

        public GameStageType _stageType;
        
        public virtual void InitializeStage()
        {
        }

        public virtual void OnEnableStage()
        {
            
        }

        public virtual void Update()
        {
            
        }

        public virtual void LateUpdate()
        {
            
        }

        public virtual void FixedUpdate()
        {
            
        }

        public virtual void OnEnable()
        {
            
        }
        
        public virtual void OnDisable()
        {
            
        }

        public virtual void SwitchNext()
        {
        }

        public virtual bool IsStageCleared()
        {
            return true;
        }
        
        
    }
}