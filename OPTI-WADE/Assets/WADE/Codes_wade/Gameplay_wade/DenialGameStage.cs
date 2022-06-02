using System.Collections.Generic;
using System.Linq;
using Lean.Touch;
using UnityEngine;
using UnityEngine.Events;
using WADE.Codes.CameraMrg;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.ItemsCtrl;
using WADE.Codes_wade.Core_wade;
using WADE.Codes_wade.Gameplay_wade;
using WADE.Codes_wade.Helpers_wade;
using WADE.Codes_wade.ItemsCtrl_wade;

namespace WADE.Codes.Gameplay
{
    /// <summary>
    ///  denial stage main controller  
    /// </summary>
    public class DenialGameStage:BaseGameStage
    {
        // dragging cache
        private Rigidbody selectedRigidbody;
        private bool _mouseState;
        
        // components
        private DenialGameLogicState danialState;
        private WADECharacterController _player;
        private SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        private DenialSpawn _denialSpawn;

        // states
        private bool isLoaded = false;

        public DenialGameStage()
        {
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _stageType = GameStageType.A;
        }

        public override void InitializeStage()
        {
            base.InitializeStage();

            if (_gameMain._instanceRoot == null)
            {
                _gameMain._instanceRoot = new GameObject("Instance_Root");
            }
            
            _player = _gameMain.WadeCharacterController;
            VirtualCamCtrl.Instance.BindFollowTarget(_player.transform);
            _gameMain.wadeCamera = DragRigidbodyHelper.Instance.GetComponent<Camera>();
            isLoaded = true;
            _player.gameObject.SetActive(true);
        }

        public override void Update()
        {
            base.Update();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
           
        }

        public override void LateUpdate()
        {
            base.LateUpdate();
            CheckCharacterMoveZone();
        }

        public override void SwitchNext()
        {
            base.SwitchNext();
            EnterNextStage();
        }

        public override bool IsStageCleared()
        {
            if (_denialSpawn == null) _denialSpawn = DenialSpawn.Instance;
            return _denialSpawn.IsAllCleared();
        }

        private void CheckCharacterMoveZone()
        {
            var state = WADEGameMain.Instance._setting;
            if(state == null || _player == null ) return;
            _player.UpdateLastPosition();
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
                var denialCtrl = selectedRigidbody.GetComponent<DenialItemCtrl>();
                if (denialCtrl != null)
                {
                    denialCtrl.GetComponent<InteractableItem>().enabled = true;
                    denialCtrl?.LoseDragging();
                }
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
                var denialCtrl = selectedRigidbody.GetComponent<DenialItemCtrl>();
                if (denialCtrl != null && !denialCtrl.waitToClean)
                {
                    denialCtrl.GetComponent<InteractableItem>().enabled = false;
                    StartDrag(denialCtrl.dragbody);
                    denialCtrl.SetDragging();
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

        private void AfterSceneLoaded()
        {
           
        }


        private void EnterNextStage()
        {
            CleanScene();
            AngerGameStage angerGameStage = new AngerGameStage();
            _gameMain.SwitchStage(angerGameStage);
        }


        void CleanScene()
        {
        }
    }
}