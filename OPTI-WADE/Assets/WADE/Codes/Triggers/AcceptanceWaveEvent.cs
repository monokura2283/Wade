using UnityEngine;

namespace WADE.Codes.Triggers
{
    public class AcceptanceWaveEvent : WadeTriggerEvent
    {
        public override void WaveAction()
        {
            base.WaveAction();
            EnterAcceptStage();
            
        }

        /// <summary>
        ///  enter acceptance stage
        /// </summary>
        void EnterAcceptStage()
        {
            if ("Acceptance" != WADEGameMain.Instance.currentStage.StageName)
            {
                WADEGameMain.Instance.SwitchNext();
            }
        }
        
    }
}
