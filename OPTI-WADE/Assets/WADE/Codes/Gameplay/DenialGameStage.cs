using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using WADE.Codes.CameraMrg;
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

        private bool _mouseState;
        public Vector3 screenSpace;
        public Vector3 offset;

        private bool clearStage = false;

        private DenialGameLogicState danialState;
        private WADECharacterController _player;
        private SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        private List<DenialItemCtrl> _danialItemCtrls;

        private Rigidbody selectedRigidbody;
        private bool isLoaded = false;
        
       
        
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
            CheckCleared();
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


        private void CheckCleared()
        {
            if(clearStage || _danialItemCtrls == null) return;
             var item = _danialItemCtrls.Find(a => a.cleared == false);
             if (item == null)
             {
                 clearStage = true;
             }
        }
        
        private void CheckCharacterMoveZone()
        {
            var state = WADEGameMain.Instance._setting;
            if(state == null || _player == null ) return;
            // if (!clearStage && _player.transform.position.x 
            //     < state.GetComponent<DenialGameLogicState>().maxMoveInX)
            // {
            //     _player.UpdateLastPosition();//_player.ResetLastPosition();
            // }
            // else
            {
                _player.UpdateLastPosition();
            }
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
                selectedRigidbody = DragRigidbodyHelper.Instance.GetRigidbodyFromMouseClick();
                if (selectedRigidbody)
                {
                    var denialCtrl = selectedRigidbody.GetComponent<DenialItemCtrl>();
                    if (denialCtrl != null && !denialCtrl.cleared)
                    {
                        denialCtrl.SetDragging();
                        DragRigidbodyHelper.Instance.SetMove(true);
                        _gameMain.characterInteractable = false;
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
                    _gameMain.characterInteractable = true;
                    _gameMain.draggingObject = null;
                }
            }
        }

       

        private void AfterSceneLoaded()
        {
            _gameMain._wadeCharacterController = GameObject
                .Instantiate(Resources.Load<GameObject>("prefabs/WadeMainCharacter"))
                .GetComponent<WADECharacterController>();
            var denialRoot = GameObject.Instantiate(Resources.Load<GameObject>("prefabs/DenialObstacles"));
            denialRoot.transform.position = Vector3.zero;
            _danialItemCtrls = denialRoot.GetComponentsInChildren<DenialItemCtrl>().ToList();
            _player = _gameMain._wadeCharacterController;
          VirtualCamCtrl.Instance.BindFollowTarget(_player.transform);
          isLoaded = true;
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