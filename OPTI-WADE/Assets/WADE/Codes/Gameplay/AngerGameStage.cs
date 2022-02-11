using UnityEngine;
using WADE.Codes.GameMrgs;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Gameplay
{
    public class AngerGameStage:BaseGameStage
    {
        private readonly SceneMrg _sceneMrg;
        private WADEGameMain _gameMain;
        private GameObject obsatcles;
        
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
            obsatcles = GameObject.Instantiate(Resources.Load<GameObject>("prefabs/AngerObstacles"));
        }

        private void EnterNextStage()
        {
            BargainingGameStage bargainingGameStage = new BargainingGameStage();
            _gameMain.SwitchStage(bargainingGameStage);
        }
        
        
        private bool _mouseState;
        private GameObject target;
        public Vector3 screenSpace;
        public Vector3 offset;
        
        // private helpers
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
            if (obsatcles != null)
            {
                GameObject.Destroy(obsatcles);
            }
        }
    }
}