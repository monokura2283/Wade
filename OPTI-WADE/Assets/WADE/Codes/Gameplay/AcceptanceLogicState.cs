using UnityEngine;

namespace WADE.Codes.Gameplay
{
    public class AcceptanceLogicState:BaseLogicState
    {
        [SerializeField]
        private GameObject colorfulProcessing;
        [SerializeField]
        private GameObject blackWhiteProcessing;

        public void SwitchColorPostProcessing(bool isColorOn)
        {
            colorfulProcessing.SetActive(isColorOn);
            blackWhiteProcessing.SetActive(!isColorOn);
        }
    }
}