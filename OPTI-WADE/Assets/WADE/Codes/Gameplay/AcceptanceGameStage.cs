using WADE.Codes.GameMrgs;

namespace WADE.Codes.Gameplay
{
    public class AcceptanceGameStage:BaseGameStage
    {
        private readonly SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        
        
        public AcceptanceGameStage()
        {
            _stageName = "End Game Stage";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            InitializeStage();
        }

        public override void InitializeStage()
        {
            base.InitializeStage();
            var logicState =  gameSetting.GetComponent<AcceptanceLogicState>();
            logicState.SwitchColorPostProcessing(false);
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
            EndGameStage endGameStage = new EndGameStage();
            _gameMain.SwitchStage(endGameStage);
        }
    }
}