using UnityEngine;
using WADE.Codes;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.Gameplay;
using WADE.Codes.ItemsCtrl;
using WADE.Codes_wade.Helpers_wade;
using WADE.Codes_wade.ItemsCtrl_wade;

namespace WADE.Codes_wade.Gameplay_wade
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
                var selectObject =   DragRigidbodyHelper.Instance.GetObjectFromMouseClick();
                selectedRigidbody = selectObject?.GetComponent<Rigidbody>();
                
                if (selectedRigidbody)
                {
                    var bargainItem = selectedRigidbody.GetComponent<BargainItemBaseCtrl>();
                    if (bargainItem != null ) // todo not in water
                    {  
                        StartDrag(bargainItem.dragbody);
                        bargainItem.SetDragging();
                        _player.CanManualMove = false;
                    }
                }
            }
            if (Input.GetMouseButtonUp(0))
            {
                if (selectedRigidbody)
                {
                    var angerItemBase = selectedRigidbody.GetComponent<BargainItemBaseCtrl>();
                    angerItemBase?.LoseDragging();
                    RemoveSelectBody();
                    selectedRigidbody = null;
                    _player.CanManualMove = true;
                }
            }
            
        }
        
        private void StartDrag(Dragbody rigidbody)
        {
            DragRigidbodyHelper.Instance.DragRigidbody(rigidbody,true);
        }

        private void RemoveSelectBody()
        {
            if (selectedRigidbody != null)
            {
                DragRigidbodyHelper.Instance.RemoveRigidbody(selectedRigidbody);
            }
        }
    }
}