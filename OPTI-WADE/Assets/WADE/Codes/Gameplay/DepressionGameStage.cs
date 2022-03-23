using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.Helpers;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Gameplay
{
    public class DepressionGameStage:BaseGameStage
    {
        private readonly SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        private WADECharacterController _player;
        
        public DepressionGameStage()
        {
            _stageName = "Depression Game Stage";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _player = _gameMain.WadeCharacterController;
        }
        public override void Update()
        {
            base.Update();
            DetectCharacterMove();
        }


        void DetectCharacterMove()
        {
            if (Input.GetMouseButtonUp(0))
            {
                _player.CanManualMove= true;
                _gameMain.draggingObject = null;
                DragRigidbodyHelper.Instance.SetMove(false);
            }
        }
        
        
        public override void SwitchNext()
        {
            base.SwitchNext();
            EnterNextStage();
        }

        private void EnterNextStage()
        {
            AcceptanceGameStage acceptanceGameStage = new AcceptanceGameStage();
            _gameMain.SwitchStage(acceptanceGameStage);
        }
    }
}