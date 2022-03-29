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
        private List<DenialItemCtrl> _danialItemCtrls;
        // states
        private bool isLoaded = false;
       [SerializeField] private bool IsClearedStage = false; // just open for checking 

        public DenialGameStage()
        {
            _sceneName = "WadeNormal";
            _stageName = "DenialGameStage";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _sceneMrg.SceneLoaded.AddListener(AfterSceneLoaded);
        }

        public override void InitializeStage()
        {
            base.InitializeStage();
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
            var item = _danialItemCtrls.Find(a => a.waitToClean == false);
            if (item == null)
            {
                IsClearedStage = true;
            }
            return IsClearedStage;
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
                        denialCtrl.SetDragging();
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
                        var denialCtrl = _gameMain.draggingObject.GetComponent<DenialItemCtrl>();
                        denialCtrl.LoseDragging();
                    }
                    _player.CanManualMove = true;
                    _gameMain.draggingObject = null;
                }
            }
        }

        private void AfterSceneLoaded()
        {
            _gameMain.WadeCharacterController = GameObject
                .Instantiate(Resources.Load<GameObject>("prefabs/WadeMainCharacter"))
                .GetComponent<WADECharacterController>();
            _player = _gameMain.WadeCharacterController;
          VirtualCamCtrl.Instance.BindFollowTarget(_player.transform);
          _gameMain.wadeCamera = DragRigidbodyHelper.Instance.GetComponent<Camera>();
          isLoaded = true;
        }


        private void EnterNextStage()
        {
            CleanScene();
            AngerGameStage angerGameStage = new AngerGameStage();
            _gameMain.SwitchStage(angerGameStage);
        }

        private void IsAllObjectCleared()
        {
           
        }

        void CleanScene()
        {
        }
    }
}