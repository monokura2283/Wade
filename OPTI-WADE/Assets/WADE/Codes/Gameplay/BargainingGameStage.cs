using UnityEngine;
using WADE.Codes.GameMrgs;

namespace WADE.Codes.Gameplay
{
    public class BargainingGameStage:BaseGameStage
    {
        private readonly SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        
        public BargainingGameStage()
        {
            _stageName = "BargainingGameStage";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            Debug.Log("Enter Bargaining Stage");
        }
        public override void Update()
        {
            base.Update();
        }
      
        public override void SwitchNext()
        {
            base.SwitchNext();
            EnterNextStage();
        }

        private void EnterNextStage()
        {
            DepressionGameStage depressionGameStage = new DepressionGameStage();
            _gameMain.SwitchStage(depressionGameStage);
        }
    }
}