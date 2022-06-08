using UnityEngine;
using WADE.Codes;
using WADE.Codes.ItemsCtrl;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.Floater_wade;
using WADE.Codes_wade.Helpers_wade;
using WADE.Codes_wade.SoundSystem_wade;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class AngerItemBaseCtrl : MonoBehaviour
    {
        [Header("碰撞次数")]
        [SerializeField]        
        private int collisionMaxCount = 3; // 
        [Header("刚体参数")]
        [SerializeField] private float draggingDrag = 5;
        [SerializeField] private float idleDrag = 30;
        [Header("运行时状态")]
        [SerializeField] private ItemGameState itemRunningState;
        [SerializeField] private ItemHeight itemHeight;

        [Header("陷入高度")] private float dampHeight = -0.25f;
        [Header("入水高度")] private float inWaterHeight = 0f;
        [Header("破碎预制体")]
        [SerializeField] private GameObject _shatterredPrefab;
        [Header("破碎材质")]
        [SerializeField] private Material _crackeddMaterial;
        [SerializeField] private Material _shatterredMaterial;
        [Header("破碎音效")]
        [SerializeField] private SoundEventAsset _crackedSound;
        [SerializeField] private SoundEventAsset _shatterredSound;
       [HideInInspector] public int CollisionMaxCount => collisionMaxCount;

        private Floater _floater;
        private Rigidbody _rigidbody;
        private Collider _collider;
        private Vector3 spawnPosition;

        public Dragbody dragbody;
        public MovementControl movementControl = MovementControl.NONE;
        private void Start()
        {
            itemRunningState = ItemGameState.Normal;
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.maxAngularVelocity = 3.5f;
            _collider = GetComponent<Collider>();
            _floater = GetComponent<Floater>();
            dragbody = new Dragbody(_rigidbody);
        }

        /// <summary>
        ///  dealing with collision
        /// </summary>
        /// <param name="collisionCount"></param>
        public void CrackItem(int collisionCount)
        {
            if(itemHeight != ItemHeight.OutWater) return;
            
            if (collisionCount == 1)
            {
                transform.GetComponent<MeshRenderer>().material = _crackeddMaterial;
            }
            else if (collisionCount == 2)
            {
                transform.GetComponent<MeshRenderer>().material = _shatterredMaterial;
            }
            //sfx
            SoundManager.PlayAudio(_crackedSound, transform);
        }
        /// <summary>
        ///  destroy
        /// </summary>
        /// <param name="destination"></param>
        public void CrushItem(Vector3 destination)
        {
            _floater.enabled = false;
            _rigidbody.useGravity = true;
            _collider.enabled = false;
            var shatteredObj = Instantiate(_shatterredPrefab, transform.position, transform.rotation);
            shatteredObj.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
            shatteredObj.transform.localScale = transform.localScale;
            //sfx
            SoundManager.PlayAudio(_shatterredSound);
            CleanSelf();
        }
        
        /// <summary>
        ///  change the drag
        /// </summary>
        public void SetDragging()
        {
            movementControl = MovementControl.SWIPE;
            _rigidbody.drag = draggingDrag;
        }

        private void FixedUpdate()
        {
            /*
            if (itemHeight == ItemHeight.InWater)
            {
                if (dragbody.velocity.y < 0)
                {
                    dragbody.forceAmount =
                        (1 - (inWaterHeight - transform.position.y) / (inWaterHeight - dampHeight)) * 100f;
                }
                else
                {
                    dragbody.forceAmount = 500;
                }
            }
            else if (itemHeight == ItemHeight.OutWater)
            {
                dragbody.forceAmount = 500;
                
            }
            else if(itemHeight == ItemHeight.Damped)
            {
                if (dragbody.velocity.y < 0 || _rigidbody.velocity.y < 0)
                {
                    var pos = _rigidbody.transform.position;
                    _rigidbody.position = new Vector3(pos.x,dampHeight,pos.z);
                }
                else
                {
                    dragbody.forceAmount = 500;
                }
            }
            */
            
            if (movementControl == MovementControl.SWIPE)
            {
                _rigidbody.velocity = dragbody.velocity;
            }

            if (transform.position.y >= spawnPosition.y)
            {
                _collider.enabled = true;
            }
        
            UpdateBackMoving(); 
        }


        private void Update()
        {
            // update water status
            if (transform.position.y < inWaterHeight)
            {
                if (_floater.enabled == true)
                {
                    _floater.enabled = false;
                }
                itemHeight = ItemHeight.InWater;
            }
            if (transform.position.y < dampHeight)
            {
                itemHeight = ItemHeight.Damped;
            } 
            if (transform.position.y > inWaterHeight)
            {
                if (_floater.enabled == false)
                {
                    _floater.enabled = true;
                }
                itemHeight = ItemHeight.OutWater;
            }
        }


        public void LoseDragging()
        {
            _rigidbody.drag = idleDrag;
            DragRigidbodyHelper.Instance.RemoveRigidbody(_rigidbody);
            movementControl =MovementControl.NONE;
        }

        #region MovingBack

        private void UpdateBackMoving()
        {
            float factor = 1;
            if (itemRunningState == ItemGameState.Return)
            {
                var dist =  Vector2.Distance(spawnPosition, transform.position);
                if (dist < .8)
                {
                    factor = dist;
                }
 
                if (dist < 0.3)
                {
                    factor = 0;
                    GetComponent<Collider>().enabled = true;
                    _floater.enabled = true;
                    itemRunningState = ItemGameState.Normal;
                }
                
                _rigidbody.velocity = (spawnPosition - transform.position).normalized * factor ;
            }
        }
        
        public void ThrowBack()
        {
            itemRunningState = ItemGameState.Return;
            _floater.enabled = false;
            _rigidbody.velocity = Vector3.zero;
            var revertDir = (spawnPosition - transform.position).normalized;
            _rigidbody.velocity = revertDir;
        }

        #endregion

        #region Status
        public bool IsDead()
        {
            return itemRunningState == ItemGameState.B_Dead;
        }

        public void SetSpawnPosition(Vector3 pos)
        {
            spawnPosition = pos;
        }
        #endregion

        #region Clean

        void CleanSelf()
        {
            if (movementControl == MovementControl.SWIPE)
            {
                WADEGameMain.Instance._wadeCharacterController.CanManualMove = true;
            }
            itemRunningState = ItemGameState.B_Dead;
            Destroy(gameObject);
        }


        private void OnDestroy()
        {
            var spawn = AngerSpawn.Instance;
            spawn?.RemoveItem(this);
            dragbody.needRemove = true;            
            _crackedSound = null;
            _shatterredSound = null;
        }

        #endregion

        private enum ItemHeight
        {
            InWater,
            Damped,
            OutWater
        }
    }
    
    
  
}


