using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.Helpers;
using WADE.Codes.ItemsCtrl;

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
            _stageName = "AngerStage";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            _player = _gameMain.WadeCharacterController;
            InitializeStage();
        }

        #region overrides
        public override void Update()
        {
            base.Update();
            DetectDraggingObject();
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

        #region dragging logic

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
                    var angerItem = selectedRigidbody.GetComponent<AngerItemBaseCtrl>();
                    if (angerItem != null && !angerItem.IsDead())
                    {
                        angerItem.SetDragging();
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
                        var angerItemBase = _gameMain.draggingObject.GetComponent<AngerItemBaseCtrl>();
                        angerItemBase.LoseDragging();
                    }
                    _player.CanManualMove = true;
                    _gameMain.draggingObject = null;
                }
            }
        }


        #endregion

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