using WADE.Codes.GameMrgs;

namespace WADE.Codes.Gameplay
{
    public class AngerGameStage:BaseGameStage
    {
        private readonly SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        
        public AngerGameStage()
        {
            _stageName = "AngerStage";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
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
            BargainingGameStage bargainingGameStage = new BargainingGameStage();
            _gameMain.SwitchStage(bargainingGameStage);
        }
    }
}