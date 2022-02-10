using UnityEngine;
using UnityEngine.Events;

namespace WADE.Codes.Gameplay
{
    public class BaseGameStage
    {
        protected string _sceneName;
        protected string _stageName;
        public string SceneName => _sceneName;
        public string StageName => _stageName;
        private GameplaySetting _setting = null;


        protected GameplaySetting gameSetting
        {
            get{
                if (_setting == null)
                {
                    _setting = GameplaySetting.Instance;
                }

                return _setting;
            }
        }
        
        public virtual void InitializeStage()
        {
            
        }

        public virtual void OnEnableStage()
        {
            
        }

        public virtual void Update()
        {
            
        }

        public virtual void SwitchNext()
        {
            Debug.Log("Next Scene");
        }
    }
}