using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Gameplay;
using WADE.Codes.Helpers;
using WADE.Codes.SoundSystem;

namespace WADE.Codes.ItemsCtrl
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

        [Header("丢失拖拽高度")] private float loseDragHeight = -0.5f;
        [Header("破碎预制体")]
        [SerializeField] private GameObject _shatterredPrefab;
        [Header("破碎材质")]
        [SerializeField] private Material _crackeddMaterial;
        [SerializeField] private Material _shatterredMaterial;
        [Header("破碎音效")]
        [SerializeField] private SoundEventAsset _crackedSound;
        [SerializeField] private SoundEventAsset _shatterredSound;
       [HideInInspector] public int CollisionMaxCount => collisionMaxCount;

        private Floater.Floater _floater;
        private Rigidbody _rigidbody;
        private Collider _collider;
        private Vector3 spawnPosition;
        
        private void Start()
        {
            itemRunningState = ItemGameState.Normal;
            _rigidbody = GetComponent<Rigidbody>();
            _rigidbody.maxAngularVelocity = 2;
            _collider = GetComponent<Collider>();
            _floater = GetComponent<Floater.Floater>();
        }

       

        public void CrackItem(int collisionCount)
        {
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

        public void CrushItem(Vector3 destination)
        {
            _floater.enabled = false;
            _rigidbody.useGravity = true;
            _collider.enabled = false;
            var shatterredObj = Instantiate(_shatterredPrefab, transform.position, transform.rotation);
            shatterredObj.transform.localScale = transform.localScale;
            //sfx
            SoundManager.PlayAudio(_shatterredSound);
            CleanSelf();
        }
        
        /// <summary>
        ///  change the drag
        /// </summary>
        public void SetDragging()
        {
            itemRunningState = ItemGameState.Dragging;
            _rigidbody.drag = draggingDrag;
        }


        private void FixedUpdate()
        {
            if (transform.position.y < loseDragHeight)
            {
                LoseDragging();
                _collider.enabled = false;
                _rigidbody.velocity += Vector3.up * Time.fixedDeltaTime *0.2f;
            }

            if (transform.position.y >= spawnPosition.y)
            {
                _collider.enabled = true;
            }

            if (itemRunningState != ItemGameState.Dragging)
            {
                var speed = _rigidbody.velocity.magnitude;
                speed = Mathf.Clamp(speed, 0, 2);
                _rigidbody.velocity = _rigidbody.velocity.normalized * speed;
            }
          
            UpdateBackMoving(); 
        }


        public void LoseDragging()
        {
            if (itemRunningState == ItemGameState.Dragging)
            {
                itemRunningState = ItemGameState.Normal;
            }
            _rigidbody.drag = idleDrag;

            if (DragRigidbodyHelper.Instance.selectedRigidbody == _rigidbody)
            {
                DragRigidbodyHelper.Instance.SetMove(false);
            }
            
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
            itemRunningState = ItemGameState.B_Dead;
            Destroy(gameObject);
        }


        private void OnDestroy()
        {
            var spawn = AngerSpawn.Instance;
            spawn?.RemoveItem(this);

            _crackedSound = null;
            _shatterredSound = null;
        }

        #endregion
    }
    
    
}
