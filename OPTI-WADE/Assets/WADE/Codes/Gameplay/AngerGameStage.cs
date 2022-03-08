using UnityEngine;
using WADE.Codes.GameMrgs;
using WADE.Codes.Helpers;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Gameplay
{
    public class AngerGameStage:BaseGameStage
    {
        
        // hub
        private readonly SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        //game flow
        [SerializeField]
        private int killedCount = 0;
        
        // dragging
        private Rigidbody selectedRigidbody;
        private bool isLoaded = false;

        // spawn points
        private AngerSpawn _angerSpawn;
       
        
        
        public AngerGameStage()
        {
            _stageName = "AngerStage";
            _sceneMrg = SceneMrg.Instance;
            _gameMain = WADEGameMain.Instance;
            InitializeStage();
        }
        public override void Update()
        {
            base.Update();
            DetectDraggingObject();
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
                    var angerItem = selectedRigidbody.GetComponent<AngerItemBaseCtrl>();
                    if (angerItem != null && !angerItem.IsDead())
                    {
                        angerItem.SetDragging();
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
                        var angerItemBase = _gameMain.draggingObject.GetComponent<AngerItemBaseCtrl>();
                        angerItemBase.LoseDragging();
                    }
                    _gameMain.characterInteractable = true;
                    _gameMain.draggingObject = null;
                }
            }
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
            var root = GameObject.Instantiate(Resources.Load<GameObject>("prefabs/AngerObstacles"));
            _angerSpawn = root.GetComponent<AngerSpawn>();
            isLoaded = true;
        }

        private void EnterNextStage()
        {
            BargainingGameStage bargainingGameStage = new BargainingGameStage();
            _gameMain.SwitchStage(bargainingGameStage);
        }

        public void CollectItem()
        {
            killedCount++;
            if (killedCount % 2 == 0 && killedCount < _angerSpawn.MaxCount)
            {
                _angerSpawn.SpawnItems();
            }

            if (killedCount >= _angerSpawn.MaxCount)
            {
                // clean game stage
            }
        }
      
        private void CleanUp()
        {
            
        }
    }
}