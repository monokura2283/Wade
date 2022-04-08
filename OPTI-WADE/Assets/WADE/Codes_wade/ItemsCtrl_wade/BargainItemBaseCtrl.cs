using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using WADE.Codes_wade.Helpers_wade;
using WADE.Codes_wade.Util_wade.Extents_wade;
using Random = UnityEngine.Random;

namespace WADE.Codes_wade.ItemsCtrl_wade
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
         private float inWaterHeight = -.2f;
        [SerializeField] private float swimInXSpeed = 1f;
        [SerializeField] private float swimYFactor = .2f;
        [SerializeField] private float swimTimer = 0f;
        private float seaPlaneY = -0.2f;
        #endregion

        #region component
        private Rigidbody _rigidbody;
        public CapsuleCollider _collider;
        private Vector3 spawnPosition;
        #endregion

        #region variables
        private float outWaterCounter = 0;
        private bool onHandMark = false;
   
        private bool colliderIsTrigger = false;
        #endregion

        private Vector3 lastPosition;
        public bool isNotMoving = false;

        //cached        
        public Dragbody dragbody;
        private BargainHand _hand;
        private BargainBalance _balance;
        
        private float oriZ;
        private float addZ = -0.2f;


        #region Mono

           
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<CapsuleCollider>();
            dragbody = new Dragbody(_rigidbody);
            swimTimer = Random.Range(1, 20);
            swimYFactor = Random.Range(0.1f, 0.25f);
            movementControl = MovementControl.NONE;
            oriZ = transform.position.z;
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
            
            if (itemHeight == ItemHeight.OutWater && RunningState != ItemGameState.C_OnHand && movementControl == MovementControl.NONE)
            {
                
            }
        }



        private void FixedUpdate()
        {
/*            if (itemHeight == ItemHeight.OutWater && RunningState != ItemGameState.C_OnHand && movementControl == MovementControl.NONE)
            {
                _rigidbody.velocity += Physics.gravity* 0.1f * Time.fixedDeltaTime;    
            }*/
            
            // in water swim
            if (itemHeight == ItemHeight.InWater && movementControl == MovementControl.NONE )
            {
              
                _rigidbody.SetVelX(swimInXSpeed);
                var newPosY = spawnPosition.y + swimYFactor * Mathf.Sin(swimTimer);
                newPosY = Mathf.Clamp(newPosY, -1f, -0.3f);
                transform.SetPosY(newPosY);
            }
            
            // update dragging movement
            if (movementControl == MovementControl.SWIPE)
            {
                _rigidbody.velocity = dragbody.velocity;
            }
        }
        
            
        private void OnDestroy()
        {
            dragbody.needRemove = true;
        }

        #endregion
        
          /// <summary>
        ///  wake up and move
        /// </summary>
        /// <param name="weight"></param>
        public void WakeUp(BargainBalance balance, int weight = -1)
        {
            massValue = weight <= 0 ? massValue : weight;
            transform.name = $"fish_{massValue}";
            _collider.isTrigger = true;
            _balance = balance;
            DOTween.To(x => swimInXSpeed = x, 0, 1, 0.5f).SetEase(Ease.Linear);
            gameObject.SetActive(true);
        }

        public void SetDragging()
        {
            if (_balance.IsBalanced())
            {
                transform.DOShakeRotation(0.2f, 9f, 10);
                return;
            }
            transform.DOKill();
            
            _hand?.RemoveFeather(this);
            _rigidbody.velocity = Vector3.zero;
            GetComponent<BargainItemSelfSwing>().StopSwing(0.5f);
            
            ChangeMovementControl(MovementControl.SWIPE);
            transform.DOMoveZ(oriZ + addZ, 0.2f).SetEase(Ease.InOutCubic);


        }

        /// <summary>
        ///  update movement control type with some settings
        /// </summary>
        /// <param name="type"></param>
        public void ChangeMovementControl(MovementControl type)
        {
            if (movementControl != type)
            {
                switch (type)
                {
                    case MovementControl.SWIPE:
                        _hand = null;
                        _collider.isTrigger = true;
                        _rigidbody.velocity = Vector3.zero;
                         DOTween.Kill(transform);
                        break;
                    case MovementControl.TWEEN:
                        _rigidbody.velocity = Vector3.zero;
                        break;
                }
                movementControl = type;
            }
        }
        
        /// <summary>
        ///  on mouseup lose dragging
        /// </summary>
        public void LoseDragging()
        {
            if (_balance.IsBalanced()) return;
            //transform.DOKill();
            
            _rigidbody.velocity = Vector3.zero;
            DragRigidbodyHelper.Instance.RemoveRigidbody(_rigidbody);
            ChangeMovementControl(MovementControl.NONE);
            var hand =_balance.IsInAnyHand(transform.position);
            BeenCaught(hand);

            
            //transform.DOMoveZ(oriZ, 0.2f).SetEase(Ease.InOutCubic);
            
            // keep moving forward
            if (transform.position.y < seaPlaneY )
            {
                spawnPosition.y = transform.position.y;
                swimTimer = Mathf.PI;
                DOTween.To(x => swimInXSpeed = x, 0, 1, 0.5f).SetEase(Ease.Linear);
            }
            else if (itemRunningState == ItemGameState.C_NotOnHand)
            {
                transform.DOMoveY(transform.position.y + 2f, 3.5f).SetEase(Ease.InCubic);
                GetComponent<BargainItemSelfSwing>().StartSwing(3.5f);
            }
            
            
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

 

        public void SetSpawnPosition(Vector3 spawnPos)
        {
            spawnPos.y = Mathf.Clamp(spawnPos.y, -1, -0.21f);
            spawnPosition = spawnPos;
            
        }

        public void Respawn()
        {
            itemRunningState = ItemGameState.C_FISH;
            _rigidbody.velocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            transform.localEulerAngles = new Vector3(0, 180, 90);
            transform.position = spawnPosition;
            swimTimer = Random.Range(1, 20);
            swimYFactor = Random.Range(0.1f, 0.25f);
            ChangeItemHeight(ItemHeight.InWater);
            ChangeMovementControl(MovementControl.NONE);
        }


        /// <summary>
        ///  stay in hand area
        /// </summary>
        /// <param name="inHand"></param>
        public void BeenCaught(BargainHand inHand)
        {
            if (inHand == null)
            {
                itemRunningState = ItemGameState.C_NotOnHand;              
            }
            
            if (inHand != _hand)
            {
                _hand = inHand;

                if (_hand != null)
                {               
                    itemRunningState = ItemGameState.C_OnHand;
                    var dist = _hand.CatchFeather(this);
                    var tweenTime = dist * 6f;
                    transform.GetComponent<BargainItemSelfSwing>().StartSwing(tweenTime);
                    // transform.DOLocalMove(Vector3.zero, tweenTime).SetEase(Ease.InOutCubic).OnComplete(() =>
                    // {
                    //     _balance.UpdateBalance();
                    // }).OnStart(() => { ChangeMovementControl(MovementControl.TWEEN); });  
                }
              
            }
        }


        #region keep for good

        void FallOff()
        {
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
                    if (itemCtrl._hand != null)
                    {
                        itemCtrl._hand.PushIntoPool(this);
                    }
                }
            }
            itemRunningState = _collider.isTrigger?  ItemGameState.C_OnHand : ItemGameState.C_Falling;
            _rigidbody.velocity = Vector3.zero;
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

        #endregion
        
    }
}
