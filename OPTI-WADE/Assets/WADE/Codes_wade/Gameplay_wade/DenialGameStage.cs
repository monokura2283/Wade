using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using WADE.Codes.CameraMrg;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.Helpers;
using WADE.Codes.ItemsCtrl;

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
            _sceneName = "WadeNormal";
            _stageName = "DenialGameStage";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
        }

        public override void InitializeStage()
        {
            base.InitializeStage();

            if (_gameMain._instanceRoot == null)
            {
                _gameMain._instanceRoot = new GameObject("Instance_Root");
            }
            
            _gameMain.WadeCharacterController = GameObject
                .Instantiate(Resources.Load<GameObject>("prefabs_wade/WadeMainCharacter_wade"),_gameMain._instanceRoot.transform)
                .GetComponent<WADECharacterController>();
            _player = _gameMain.WadeCharacterController;
            VirtualCamCtrl.Instance.BindFollowTarget(_player.transform);
            _gameMain.wadeCamera = DragRigidbodyHelper.Instance.GetComponent<Camera>();
            isLoaded = true;
        }

        public override void Update()
        {
            base.Update();
            DetectDraggingObject();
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
                    var denialCtrl = selectedRigidbody.GetComponent<DenialItemCtrl>();
                    if (denialCtrl != null && !denialCtrl.waitToClean)
                    {
                        StartDrag(denialCtrl.dragbody);
                        denialCtrl.SetDragging();
                        _player.CanManualMove = false;
                    }
                }
            }
            if (Input.GetMouseButtonUp(0))
            {
                //Release selected Rigidbody if there any
                if (selectedRigidbody)
                {
                    var denialCtrl = selectedRigidbody.GetComponent<DenialItemCtrl>();
                    denialCtrl?.LoseDragging();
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