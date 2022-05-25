using Lean.Touch;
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
            _stageType = GameStageType.C;
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _player = _gameMain.WadeCharacterController;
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
            DepressionGameStage depressionGameStage = new DepressionGameStage();
            _gameMain.SwitchStage(depressionGameStage);
        }
        
        
        public override void OnEnable()
        {
            // Hook into the events we need
            LeanTouch.OnFingerDown  += OnFingerDown;
            LeanTouch.OnFingerUp  += OnFingerUp;
        }

        private void OnFingerUp(LeanFinger obj)
        {
            if (!isLoaded)
            {
                return;
            }
            if (selectedRigidbody)
            {
                var angerItemBase = selectedRigidbody.GetComponent<BargainItemBaseCtrl>();
                angerItemBase?.LoseDragging();
                RemoveSelectBody();
                selectedRigidbody = null;
                _player.CanManualMove = true;
            }
        }

        private void OnFingerDown(LeanFinger obj)
        {
            if (!isLoaded)
            {
                return;
            }
            var selectObject =   DragRigidbodyHelper.Instance.GetObjectFromMouseClick(obj);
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


        public override void OnDisable()
        {
            // Unhook the events
            LeanTouch.OnFingerDown  -= OnFingerDown;
            LeanTouch.OnFingerUp  -= OnFingerUp;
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