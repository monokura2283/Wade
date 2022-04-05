using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WADE.Codes.Helpers;
using WADE.Codes_wade.ItemsCtrl_wade;
using WADE.Codes_wade.Util_wade.Extents_wade;
using Random = UnityEngine.Random;

namespace WADE.Codes.ItemsCtrl
{
    
    /// <summary>
    ///  fish item controller
    /// </summary>
    public class BargainItemBaseCtrl : MonoBehaviour
    {
        private enum ItemHeight
        {
            InWater,
            OutWater
        }
     
        [Header("运行时状态")]
        [SerializeField] private ItemGameState itemRunningState = ItemGameState.C_FISH;
        //status 
        public ItemGameState RunningState => itemRunningState;
        [SerializeField] private MovementControl movementControl = MovementControl.NONE;
        [SerializeField] private ItemHeight itemHeight;
        
        #region parameters
        [Header("Mass Value")] public int massValue = 7;
        [Header("入水高度")] private float inWaterHeight = 0f;
        [SerializeField] private float swimInXSpeed = 1f;
        [SerializeField] private float swimYFactor = .2f;
        [SerializeField] private float swimTimer = 0f;
        #endregion

        #region component
        private Rigidbody _rigidbody;
        public CapsuleCollider _collider;
        private Vector3 spawnPosition;
        private Joint _fixedJoint;
        #endregion

        #region variables
        private float timer = 0;
        private bool isJumped = false;
        private float jumpCounter = 0;
        private float outWaterCounter = 0;
        private bool onHandMark = false;
        private BargainHand _hand;
        private bool colliderIsTrigger = false;
        #endregion

        private Vector3 lastPosition;
        public bool isNotMoving = false;

        //cached        
        public Dragbody dragbody;
       
      
        
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<CapsuleCollider>();
            _fixedJoint = GetComponent<Joint>();
            dragbody = new Dragbody(_rigidbody);
            swimTimer = Random.Range(1, 20);
            swimYFactor = Random.Range(0.1f, 0.3f);
        }

      
     


        private void Update()
        {
            swimTimer += Time.deltaTime;
            
            // update water status
            if (transform.position.y < inWaterHeight)
            {
                ChangeItemHeight(ItemHeight.InWater);
            }
           
            if (transform.position.y > inWaterHeight)
            {
                ChangeItemHeight(ItemHeight.OutWater);
            }
        }



        private void FixedUpdate()
        {
            if (itemRunningState != ItemGameState.C_Animating)
            {
                colliderIsTrigger = _collider.isTrigger;
            }
            
            if (itemRunningState == ItemGameState.C_Falling)
            {
                _rigidbody.AddForce(Physics.gravity*0.1f);
                if (onHandMark)
                {
                    itemRunningState = ItemGameState.C_OnHand;
                }
                
            }

            if (itemRunningState == ItemGameState.C_OnHand)
            {
                _rigidbody.AddForce(Physics.gravity*0.1f);
            }
            
            
            // in water swim
            if (itemHeight == ItemHeight.InWater && movementControl != MovementControl.SWIPE )
            {
                _rigidbody.SetVelX(swimInXSpeed);
                transform.SetPosY(spawnPosition.y + swimYFactor *  Mathf.Sin(swimTimer));
            }
            
            // update dragging movement
            if (movementControl == MovementControl.SWIPE)
            {
                _rigidbody.velocity = dragbody.velocity;
            }
        }
        
        
        private void LateUpdate()
        {
            if (itemRunningState == ItemGameState.C_Animating)
            {
                timer = 0;
                return;
            }
            
            timer += Time.deltaTime;
            var position = transform.position;
            if (timer > .5f)
            {
                lastPosition = position;
                timer = 0;
            }
            isNotMoving = Vector3.Distance(lastPosition, position) == 0;
        }
        
          /// <summary>
        ///  wake up and move
        /// </summary>
        /// <param name="weight"></param>
        public void WakeUp(int weight = -1)
        {
            massValue = weight <= 0 ? massValue : weight;
            transform.name = $"fish_{massValue}";
            _collider.isTrigger = true;
            gameObject.SetActive(true);
        }

        public void SetDragging()
        {
            _hand?.RemoveFeather(this);
            ChangeMovementControl(MovementControl.SWIPE);
        }

        private void ChangeMovementControl(MovementControl type)
        {
            if (movementControl != type)
            {
                switch (type)
                {
                    case MovementControl.SWIPE:
                        _hand = null;
                        _collider.isTrigger = true;
                        _rigidbody.velocity = Vector3.zero;
                        break;
                }
                movementControl = type;
            }
        }
        
        public void LoseDragging()
        {
            movementControl =MovementControl.NONE;
            DragRigidbodyHelper.Instance.RemoveRigidbody(_rigidbody);
        }

        void FallOff()
        {
            RemoveJoint();
            _collider.isTrigger = false;
            var direction = new Vector3 {[_collider.direction] = 1};
            var offset = _collider.height / 2 - _collider.radius;
            var localPoint0 = _collider.center - direction * offset;
            var localPoint1 = _collider.center + direction * offset;
            var point0 = transform.TransformPoint(localPoint0);
            var point1 = transform.TransformPoint(localPoint1);
           
            var r = transform.TransformVector(_collider.radius, _collider.radius, _collider.radius);
            var radius = Enumerable.Range(0, 3).Select(xyz => xyz == _collider.direction ? 0 : r[xyz])
                .Select(Mathf.Abs).Max();
            
            var overlapped = Physics.OverlapCapsule(point0,point1,radius);
            foreach (var collider1 in overlapped)
            {
                if (collider1 == _collider)
                {
                    break;
                }

                var itemCtrl = collider1.GetComponent<BargainItemBaseCtrl>();
                if (itemCtrl == null)
                {
                    itemCtrl =  collider1.GetComponentInChildren<BargainItemBaseCtrl>();
                }
                if ( itemCtrl != null)
                {
                    _collider.isTrigger = true;
                    AddJoints();
                    if (itemCtrl._hand != null)
                    {
                        itemCtrl._hand.PushIntoPool(this);
                    }
                }
            }
            itemRunningState = _collider.isTrigger?  ItemGameState.C_OnHand : ItemGameState.C_Falling;
            _rigidbody.velocity = Vector3.zero;
        }

        

        private void ChangeItemHeight(ItemHeight type)
        {
            if (type != itemHeight)
            {
                switch (type)
                {
                    case ItemHeight.OutWater:
                        _rigidbody.SetVelX(0);
                        break;
                }
                itemHeight = type;
            }
        }

        public void OutOfHand(BargainHand hand)
        {
            onHandMark = false;
           
            RemoveJoint();
        }
        

        private void OnCollisionEnter(Collision other)
        {
            return;
            if (itemRunningState == ItemGameState.C_Animating)
            {
                return;
            }
            var bitem = other.gameObject.GetComponent<BargainItemBaseCtrl>();
            if (bitem != null && bitem._hand != null)
            {
                Debug.Log($"{name} : bitem collision {bitem.name} : {bitem._hand.name}");
                bitem._hand.PushIntoPool(this);
                AddJoints();
                return;
            }

            // var cName = other.gameObject.name.Contains("Hand");
            // if (cName && RunningState != ItemGameState.C_Drag)
            // {
            //     other.gameObject.GetComponentInChildren<BargainHand>().PushIntoPool(this);
            //     Debug.Log($"{name} : hand collision {other.gameObject.name} ");
            //     AddJoints();
            // }
        }
     


     
        private void OnDestroy()
        {
            dragbody.needRemove = true;
        }


        public void AddJoints()
        {
            itemRunningState = ItemGameState.C_OnHand;
            if (_fixedJoint == null)
            {
                _fixedJoint = gameObject.AddComponent<FixedJoint>();
                _fixedJoint.enablePreprocessing = false;
            }

            if (_hand != null)
            {
               _fixedJoint.connectedBody = _hand.GetComponentInParent<Rigidbody>();
            }
        }

        public void SwitchRunningState(ItemGameState state)
        {
            if (state == ItemGameState.C_Animating)
            {
                _collider.isTrigger = true;
            }
            else if(itemRunningState == ItemGameState.C_Animating)
            {
                _collider.isTrigger = colliderIsTrigger;
            }
            itemRunningState = state;
        }
        
        public void RemoveJoint()
        {
            if (_fixedJoint != null)
            {
                Destroy(_fixedJoint);
                _fixedJoint = null;
            }
        }
        
        
        public void SetSpawnPosition(Vector3 spawnPos)
        {
            spawnPosition = spawnPos;
        }

        public void Respawn()
        {
            isJumped = false;
            itemRunningState = ItemGameState.C_FISH;
            _rigidbody.velocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            transform.localEulerAngles = new Vector3(0, 180, 90);
            transform.position = spawnPosition;
            ChangeItemHeight(ItemHeight.InWater);
        }

        public float GetColliderHeight()
        {
            var targetBoundsExtents = _collider.bounds.extents;
            List<Vector3> vertex8List         = new List<Vector3>();                                           
            float         x                   = targetBoundsExtents.x;                                         
            float         y                   = targetBoundsExtents.y;
            float         z                   = targetBoundsExtents.z;
            vertex8List.Add(new Vector3(x,  y,  z));
            vertex8List.Add(new Vector3(x,  -y, z));
            vertex8List.Add(new Vector3(x,  y,  -z));
            vertex8List.Add(new Vector3(x,  -y, -z));
            vertex8List.Add(new Vector3(-x, y,  z));
            vertex8List.Add(new Vector3(-x, -y, z));
            vertex8List.Add(new Vector3(-x, y,  -z));
            vertex8List.Add(new Vector3(-x, -y, -z));
            float height =   (vertex8List[0] + transform.position).y;

            foreach (var vector3 in vertex8List)
            {
                var worldPos = vector3 + transform.position;
                if (worldPos.y < height)
                {
                    height = worldPos.y;
                }
            }
            return height;
        }
        
       

        /// <summary>
        ///  stay in hand area
        /// </summary>
        /// <param name="inHand"></param>
        public void BeenCaught(BargainHand inHand)
        {
            if (inHand != _hand)
            {
                itemRunningState = ItemGameState.C_OnHand;
                _hand = inHand; 
                _hand.CatchFeather(this);
            }
        }
        
    }
}
