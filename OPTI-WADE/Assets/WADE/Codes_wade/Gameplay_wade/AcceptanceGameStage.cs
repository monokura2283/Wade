using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.ItemsCtrl;
using WADE.Codes.ItemsCtrl.Accept;
using WADE.Codes_wade.Gameplay_wade;
using WADE.Codes_wade.Helpers_wade;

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
        
        private GameObject selectedObject;
        private AcceptanceItemBaseCtrl baseItemCtrl;
        /// <summary>
        ///  0 : press begin
        ///  1 : holding
        ///  -1 : press up
        /// </summary>
        private int pressStatus = -1; 
      
        #endregion

        private bool isLoaded;
        public AcceptanceGameStage()
        {
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _player = _gameMain.WadeCharacterController;
            _stageType = GameStageType.E;            
            InitializeStage();
        }

        public override void InitializeStage()
        {
            base.InitializeStage();
            var logicState =  _gameMain._setting.GetComponent<AcceptanceLogicState>();
            //logicState.SwitchColorPostProcessing(false);
            isLoaded = true;
        }

        public override void Update()
        {
            base.Update();
            DetectPressObject();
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

        public override void FixedUpdate()
        {
            base.FixedUpdate();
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
                selectedObject = DragRigidbodyHelper.Instance.GetObjectFromMouseClick();
                if (selectedObject && selectedObject.GetComponentInParent<AcceptanceItemBaseCtrl>())
                {
                    pressStatus = 0;
                    baseItemCtrl = selectedObject.GetComponentInParent<AcceptanceItemBaseCtrl>();
                    _player.CanManualMove = false;
                    
                }
            }
            else if (Input.GetMouseButton(0))
            {
                if(pressStatus == -1 || selectedObject == null) return;
                if (baseItemCtrl != null)
                {
                    pressStatus = 1;
                    baseItemCtrl.StartHolding();
                    //pp
                    WADEGameMain.Instance._setting.GetComponent<AcceptanceLogicState>()
                        .TweenBlackWhiteProcessingBloomIntensity(2f, 3f);
                }
            }else if (Input.GetMouseButtonUp(0))
            {
                pressStatus = -1;
                if (baseItemCtrl != null)
                {
                    baseItemCtrl.StopHolding();
                }
                selectedObject = null;
                baseItemCtrl = null;
                _player.CanManualMove = true;
                
                //pp
                WADEGameMain.Instance._setting.GetComponent<AcceptanceLogicState>()
                    .TweenBlackWhiteProcessingBloomIntensity(0f, 0.6f);
            }
        }
    }
}