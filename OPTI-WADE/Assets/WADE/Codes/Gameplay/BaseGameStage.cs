using UnityEngine.Events;

namespace WADE.Codes.Gameplay
{
    public class BaseGameStage
    {
        protected string _sceneName;
        public string SceneName => _sceneName;

        private GameplaySetting _setting = null;
        
        
        public GameplaySetting gameSetting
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
    }
}