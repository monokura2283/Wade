using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.Helpers;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Gameplay
{
    public class DepressionGameStage:BaseGameStage
    {
        #region component
        private readonly SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        private WADECharacterController _player;
        #endregion
        
        #region variables
        private Rigidbody selectedRigidbody;
        private bool isLoaded = false;
        #endregion
        
        public DepressionGameStage()
        {
            _stageName = "Depression Game Stage";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _player = _gameMain.WadeCharacterController;
        }

        public override void InitializeStage()
        {
            base.InitializeStage();
            isLoaded = true;
        }

        public override void Update()
        {
            base.Update();
            DetectDraggingObject();
        }

        void DetectDraggingObject()
        {
         
            if (Input.GetMouseButtonDown(0))
            {
                //Check if we are hovering over Rigidbody, if so, select it
                var selectObject =   DragRigidbodyHelper.Instance.GetObjectFromMouseClick();
                selectedRigidbody = selectObject?.GetComponent<Rigidbody>();
                if (selectedRigidbody)
                {
                    var depressionItem = selectedRigidbody.GetComponent<DepressionItemBaseCtrl>();
                    if (depressionItem != null ) 
                    {
                        DragRigidbodyHelper.Instance.SetMove(false);
                        depressionItem.ToucheBubble();
                        _player.CanManualMove = false;
                        _gameMain.draggingObject = selectedRigidbody.gameObject;
                    }
                }
            }
            if (Input.GetMouseButtonUp(0))
            {
                DragRigidbodyHelper.Instance.SetMove(false);
                if (selectedRigidbody)
                {
                    selectedRigidbody = null;
                    if (_gameMain.draggingObject != null)
                    {
                       
                    }
                  
                }
                _player.CanManualMove = true;
                _gameMain.draggingObject = null;
            }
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