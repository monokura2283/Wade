using Lean.Touch;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.ItemsCtrl;
using WADE.Codes_wade.Core_wade;
using WADE.Codes_wade.Gameplay_wade;
using WADE.Codes_wade.Helpers_wade;
using WADE.Codes_wade.ItemsCtrl_wade;

namespace WADE.Codes.Gameplay
{
    public class AngerGameStage:BaseGameStage
    {
        private AngerSpawn _spawn;
        private readonly SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        private WADECharacterController _player;
        
        // dragging
        private Rigidbody selectedRigidbody;
        private bool isLoaded = false;

        public AngerGameStage()
        {
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _player = _gameMain.WadeCharacterController;
            _stageType = GameStageType.B;
            InitializeStage();
        }

        #region overrides
        public override void Update()
        {
            base.Update();
        }
      
        public override void SwitchNext()
        {
            base.SwitchNext();
            CleanUp();
            EnterNextStage();
        }

        public override void InitializeStage()
        {
            base.InitializeStage();
            isLoaded = true;
        }

        private void EnterNextStage()
        {
            BargainingGameStage bargainingGameStage = new BargainingGameStage();
            _gameMain.SwitchStage(bargainingGameStage);
        }
        

        #endregion

        public override void OnEnable()
        {
            // Hook into the events we need
            LeanTouch.OnFingerDown  += OnFingerDown;
            LeanTouch.OnFingerUp  += OnFingerUp;
        }


        public override void OnDisable()
        {
            // Unhook the events
            LeanTouch.OnFingerDown  -= OnFingerDown;
            LeanTouch.OnFingerUp  -= OnFingerUp;
        }
        
        
        private void OnFingerDown(LeanFinger obj)
        {
            if (!isLoaded)
            {
                return;
            }
            //Check if we are hovering over Rigidbody, if so, select it
            var selectObject =   DragRigidbodyHelper.Instance.GetObjectFromMouseClick(obj);
            selectedRigidbody = selectObject?.GetComponent<Rigidbody>();
            if (selectedRigidbody)
            {
                var angerItem = selectedRigidbody.GetComponent<AngerItemBaseCtrl>();
                if (angerItem != null && !angerItem.IsDead())
                {
                    angerItem.GetComponent<InteractableItem>().enabled = false;
                    StartDrag(angerItem.dragbody);
                    angerItem.SetDragging();
                    _player.CanManualMove = false;
                }
            }
        }

        private void OnFingerUp(LeanFinger obj)
        {
            if (!isLoaded)
            {
                return;
            }
            if (selectedRigidbody)
            {
                var angerItemBase = selectedRigidbody.GetComponent<AngerItemBaseCtrl>();
                if (angerItemBase != null)
                {
                    var windEffect = angerItemBase.GetComponent<InteractableItem>();
                    windEffect.enabled = true;
                    angerItemBase?.LoseDragging();
                }
             
                RemoveSelectBody();
                _player.CanManualMove = true;
                selectedRigidbody = null;
            }
        }

        
        #region dragging logic

       


        #endregion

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

        public override bool IsStageCleared()
        {
            if (_spawn == null)
            {
                _spawn = AngerSpawn.Instance;
            }

            return _spawn.IsAllCleared();
        }


        private void CleanUp()
        {
            //todo clean assets unload resources
        }
    }
}