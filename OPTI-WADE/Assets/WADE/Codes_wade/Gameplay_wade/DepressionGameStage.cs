using Lean.Touch;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.ItemsCtrl;
using WADE.Codes_wade.Gameplay_wade;
using WADE.Codes_wade.Helpers_wade;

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
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _player = _gameMain.WadeCharacterController;
            _stageType = GameStageType.D;
        }

        public override void InitializeStage()
        {
            base.InitializeStage();
            isLoaded = true;
        }

        public override void Update()
        {
            base.Update();
        }

        
        public override void OnEnable()
        {
            // Hook into the events we need
            // LeanTouch.OnFingerDown  += OnFingerDown;
            // LeanTouch.OnFingerUp  += OnFingerUp;
        }

        private void OnFingerUp(LeanFinger obj)
        {
            // if (selectedRigidbody)                 
            // {                                      
            //     selectedRigidbody = null;          
            // }                                      
            // _player.CanManualMove = true;          
        }

        private void OnFingerDown(LeanFinger obj)
        {
            //Check if we are hovering over Rigidbody, if so, select it
            // var selectObject =   DragRigidbodyHelper.Instance.GetObjectFromMouseClick(obj);
            // selectedRigidbody = selectObject?.GetComponent<Rigidbody>();
            // if (selectedRigidbody)
            // {
            //     var depressionItem = selectedRigidbody.GetComponent<DepressionItemBaseCtrl>();
            //     if (depressionItem != null ) 
            //     {
            //         depressionItem.ToucheBubble();
            //         _player.CanManualMove = false;
            //     }
            // }
        }


        public override void OnDisable()
        {
            // Unhook the events
            LeanTouch.OnFingerDown  -= OnFingerDown;
            LeanTouch.OnFingerUp  -= OnFingerUp;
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