using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.Helpers;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Gameplay
{
    public class BargainingGameStage:BaseGameStage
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
        // dragging
  
        
        
        public BargainingGameStage()
        {
            _stageName = "BargainingGameStage";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _player = _gameMain.WadeCharacterController;
            isLoaded = true;
        }
        public override void Update()
        {
            base.Update();
            DetectDraggingObject();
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
        
        
        void DetectDraggingObject()
        {
            if (!isLoaded)
            {
                return;
            }
            
            if (Input.GetMouseButtonDown(0))
            {
                //Check if we are hovering over Rigidbody, if so, select it
                var selectObject =   DragRigidbodyHelper.Instance.GetObjectFromMouseClick();
                selectedRigidbody = selectObject?.GetComponent<Rigidbody>();
                
                if (selectedRigidbody)
                {
                    var bargainItem = selectedRigidbody.GetComponent<BargainItemBaseCtrl>();
                    if (bargainItem != null ) // todo not in water
                    {
                        bargainItem.SetDragging();
                        DragRigidbodyHelper.Instance.SetMove(true);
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
                        var angerItemBase = _gameMain.draggingObject.GetComponent<BargainItemBaseCtrl>();
                        angerItemBase.LoseDragging();
                    }
                    _player.CanManualMove = true;
                    _gameMain.draggingObject = null;
                }
            }
        }
    }
}