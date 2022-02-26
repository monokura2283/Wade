using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using WADE.Codes.CameraMrg;
using WADE.Codes.GameMrgs;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Gameplay
{
    /// <summary>
    ///  denial stage main controller  
    /// </summary>
    public class DenialGameStage:BaseGameStage
    {

        private bool _mouseState;
        private GameObject target;
        public Vector3 screenSpace;
        public Vector3 offset;

        private bool clearStage = false;

        private DenialGameLogicState danialState;
        private WADECharacterController _player;
        private SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        private GenericCamera _gameCamera;
        private List<DanialItemCtrl> _danialItemCtrls;
        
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
            Dragging();
            CheckCleared();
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
            if(state == null) return;
            if (!clearStage && _player.transform.position.x 
                < state.GetComponent<DenialGameLogicState>().midX)
            {
                 _player.ResetLastPosition();
            }
            else
            {
                _player.UpdateLastPosition();
            }
        }

        private void Dragging()
        {
            if (Input.GetMouseButtonDown (0)) {
 
                RaycastHit hitInfo;
                target = GetClickedObject (out hitInfo);
              
                if (target != null ) {
                    var denialCtrl = target.GetComponent<DanialItemCtrl>();
                    if (denialCtrl != null && !denialCtrl.cleared)
                    {
                        _mouseState = true;
                        _gameMain.characterInteractable = false;
                        screenSpace = Camera.main.WorldToScreenPoint (target.transform.position);
                        offset = target.transform.position - Camera.main.ScreenToWorldPoint (new Vector3 (Input.mousePosition.x, Input.mousePosition.y, screenSpace.z));
                        offset.z = 0;
                        // disable object
                        target.GetComponent<Floater.Floater>().Sleep();
                        _gameMain.draggingObject = target;
                    }
                }
            }
            if (Input.GetMouseButtonUp (0) )
            {
                //reset drag object
                if (_gameMain.draggingObject != null)
                {
                    var denialCtrl = _gameMain.draggingObject.GetComponent<DanialItemCtrl>();
                    if (!denialCtrl.cleared)
                    {
                        _gameMain.draggingObject.GetComponent<Collider>().isTrigger = true;
                        _gameMain.draggingObject.GetComponent<Rigidbody>().WakeUp();
                        _gameMain.draggingObject.GetComponent<Floater.Floater>().Wake();
                    }
                }
                _gameMain.characterInteractable = true;
                _mouseState = false;
                _gameMain.draggingObject = null;
            }
            
            if (_mouseState) {
                //keep track of the mouse position
                var curScreenSpace = new Vector3 (Input.mousePosition.x, Input.mousePosition.y, screenSpace.z);
                //convert the screen mouse position to world point and adjust with offset
                var curPosition = Camera.main.ScreenToWorldPoint (curScreenSpace) + offset;
                //update the position of the object in the world

                target.transform.Translate((curPosition - target.transform.position) * Time.deltaTime);
            }
        }
        
        GameObject GetClickedObject (out RaycastHit hit)
        {
            GameObject target = null;
            Ray ray = Camera.main.ScreenPointToRay (Input.mousePosition);
            if (Physics.Raycast (ray.origin, ray.direction * 10, out hit)) {
                target = hit.collider.gameObject;
            }
            return target;
        }


        private void AfterSceneLoaded()
        {
            _gameMain._wadeCharacterController = GameObject
                .Instantiate(Resources.Load<GameObject>("prefabs/WadeMainCharacter"))
                .GetComponent<WADECharacterController>();
            var denialRoot = GameObject.Instantiate(Resources.Load<GameObject>("prefabs/DenialObstacles"));
            _danialItemCtrls = denialRoot.GetComponentsInChildren<DanialItemCtrl>().ToList();
            _player = _gameMain._wadeCharacterController;
          VirtualCamCtrl.Instance.BindFollowTarget(_player.transform);
        }

        private void EnterNextStage()
        {
            CleanScene();
            AngerGameStage angerGameStage = new AngerGameStage();
            _gameMain.SwitchStage(angerGameStage);
        }


        void CleanScene()
        {
            var danialState = _gameMain._setting.GetComponent<DenialGameLogicState>();
            danialState.CleanObjects();
        }
    }
}