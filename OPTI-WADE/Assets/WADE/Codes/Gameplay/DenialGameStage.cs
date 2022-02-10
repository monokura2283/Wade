using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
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

        private SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        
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
            // setup scene
            if (gameSetting != null)
            {
                var danialState = gameSetting.GetComponent<DenialGameLogicState>();
                danialState.InitializeObjects();
            }
        }

        public override void Update()
        {
            base.Update();
            Dragging();
        }

        public override void SwitchNext()
        {
            base.SwitchNext();
            EnterNextStage();
        }


        private void Dragging()
        {
            if (Input.GetMouseButtonDown (0)) {
 
                RaycastHit hitInfo;
                 target = GetClickedObject (out hitInfo);
                if (target != null && target.GetComponent<BasicPropCtrl>()!= null ) {
                    _mouseState = true;
                    screenSpace = Camera.main.WorldToScreenPoint (target.transform.position);
                    offset = target.transform.position - Camera.main.ScreenToWorldPoint (new Vector3 (Input.mousePosition.x, Input.mousePosition.y, screenSpace.z));
                }
            }
            if (Input.GetMouseButtonUp (0)) {
                _mouseState = false;
            }
            if (_mouseState) {
                //keep track of the mouse position
                var curScreenSpace = new Vector3 (Input.mousePosition.x, Input.mousePosition.y, screenSpace.z);
 
                //convert the screen mouse position to world point and adjust with offset
                var curPosition = Camera.main.ScreenToWorldPoint (curScreenSpace) + offset;
 
                //update the position of the object in the world
                target.transform.position = curPosition;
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
            GameObject.Instantiate( Resources.Load<GameObject>("prefabs/WadeMainCharacter"));
            InitializeStage();
        }

        private void EnterNextStage()
        {
            CleanScene();
            AngerGameStage angerGameStage = new AngerGameStage();
            _gameMain.SwitchStage(angerGameStage);
        }


        void CleanScene()
        {
            var danialState = gameSetting.GetComponent<DenialGameLogicState>();
            danialState.CleanObjects();
        }
    }
}