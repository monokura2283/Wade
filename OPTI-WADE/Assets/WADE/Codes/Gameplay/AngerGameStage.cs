using UnityEngine;
using WADE.Codes.GameMrgs;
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
        private bool _mouseState;
        private GameObject target;
        public Vector3 screenSpace;
        public Vector3 offset;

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
            Dragging();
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
      
        
        // private helpers
        private void Dragging()
        {
            if (Input.GetMouseButtonDown (0)) {
 
                RaycastHit hitInfo;
                target = GetClickedObject (out hitInfo);
            
                if (target != null ) {
                    var angerItem = target.GetComponent<AngerItemBaseCtrl>();
                    if (angerItem != null && !angerItem.cleared)
                    {
                        _mouseState = true;
                        _gameMain.characterInteractable = false;
                        screenSpace = Camera.main.WorldToScreenPoint (target.transform.position);
                        offset = target.transform.position - Camera.main.ScreenToWorldPoint (new Vector3 (Input.mousePosition.x, Input.mousePosition.y, screenSpace.z));
                        offset.z = 0;
                        angerItem.GetComponent<Collider>().isTrigger = false;
                        _gameMain.draggingObject = target;
                    }
                }
            }
            if (Input.GetMouseButtonUp (0)) {
                
                if (_gameMain.draggingObject != null)
                {
                    var angerItem = _gameMain.draggingObject.GetComponent<AngerItemBaseCtrl>();
                    if (!angerItem.cleared)
                    {
                        _gameMain.draggingObject.GetComponent<Collider>().isTrigger = true;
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
        
        private GameObject GetClickedObject (out RaycastHit hit)
        {
            GameObject target = null;
            Ray ray = Camera.main.ScreenPointToRay (Input.mousePosition);
            if (Physics.Raycast (ray.origin, ray.direction * 10, out hit)) {
                target = hit.collider.gameObject;
            }
            return target;
        }

        private void CleanUp()
        {
            
        }
    }
}