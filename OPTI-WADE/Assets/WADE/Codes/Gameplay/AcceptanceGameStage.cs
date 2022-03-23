using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.Helpers;
using WADE.Codes.ItemsCtrl;
using WADE.Codes.ItemsCtrl.Accept;

namespace WADE.Codes.Gameplay
{
    public class AcceptanceGameStage:BaseGameStage
    {
        #region components
        private readonly SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        private WADECharacterController _player;
        #endregion

        #region logic variables
        private Rigidbody selectedRigidbody;
        #endregion

        private bool isLoaded;
        public AcceptanceGameStage()
        {
            _stageName = "Acceptance";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _player = _gameMain.WadeCharacterController;
            InitializeStage();
        }

        public override void InitializeStage()
        {
            base.InitializeStage();
            var logicState =  _gameMain._setting.GetComponent<AcceptanceLogicState>();
            logicState.SwitchColorPostProcessing(false);
            isLoaded = true;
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
        
        void DetectPressObject()
        {
            if (!isLoaded)
            {
                return;
            }
            
            // begin press
            if (Input.GetMouseButtonDown(0))
            {
                //Check if we are hovering over Rigidbody, if so, select it
                var selectObject =   DragRigidbodyHelper.Instance.GetRigidbodyFromMouseClick();
                selectedRigidbody = selectObject?.GetComponent<Rigidbody>();
                
                if (selectedRigidbody)
                {
                    var accptItem = selectedRigidbody.GetComponentInParent<AcceptanceItemBaseCtrl>();
                    if (accptItem != null)
                    {
                        _player.CanManualMove = false;
                        _gameMain.draggingObject = selectedRigidbody.gameObject;
                    }
                }
            }
            if (Input.GetMouseButtonUp(0))
            {
                DragRigidbodyHelper.Instance.SetMove(false);
                //Release selected Rigidbody if there any
                if (selectedRigidbody)
                {
                    selectedRigidbody = null;
                
                    if (_gameMain.draggingObject != null)
                    {
                        var angerItemBase = _gameMain.draggingObject.GetComponent<AngerItemBaseCtrl>();
                        angerItemBase.LoseDragging();
                    }
                    _player.CanManualMove = true;
                    _gameMain.draggingObject = null;
                }
            }
        }

        
        
    }
}