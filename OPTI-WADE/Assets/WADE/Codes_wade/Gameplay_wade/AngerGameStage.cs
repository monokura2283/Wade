using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.GameMrgs;
using WADE.Codes.ItemsCtrl;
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
                        StartDrag(angerItem.dragbody);
                        angerItem.SetDragging();
                        _player.CanManualMove = false;
                    }
                }
            }
            if (Input.GetMouseButtonUp(0))
            {
                if (selectedRigidbody)
                {
                    var angerItemBase = selectedRigidbody.GetComponent<AngerItemBaseCtrl>();
                    angerItemBase?.LoseDragging();
                    RemoveSelectBody();
                    _player.CanManualMove = true;
                    selectedRigidbody = null;
                }
            }
        }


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