using UnityEngine;
using WADE.Codes;
using WADE.Codes.Gameplay;
using WADE.Codes_wade.Character_wade;
using WADE.Codes_wade.Gameplay_wade;

namespace WADE.Codes_wade.Triggers_wade.EndSwitchTrigger_wade
{
    public class EndSwitchTriggerBase: MonoBehaviour
    {
        public GameStageType ToEnterType;
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<CharacterMove>() != null)
            {
                var main = WADEGameMain.Instance;
                if (ToEnterType - main.currentStage._stageType == 1)
                {
                    main.SwitchNext();
                    gameObject.SetActive(false);
                    Debug.Log($"now is in the {ToEnterType}");    
                }
            }
        }
    }
}