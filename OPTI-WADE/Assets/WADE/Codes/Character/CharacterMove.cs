using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Helpers;
using WADE.Codes.InputMrg;
using WADE.Codes.SoundSystem;

namespace WADE.Codes.Character
{
    public class CharacterMove : MonoBehaviour
    {
        [SerializeField] private float speed = 0.6f;
        private WADECharacterController _wadeCharacterController;
        private SwipeMoveInput _swipeMoveInput;
        public Animator _animator;
        [FormerlySerializedAs("isWalking")] [SerializeField] private bool _isWalking = false;
        private bool moveLeft = true;
        [FormerlySerializedAs("timeCounter")] [SerializeField] private float _timeCounter = 0;
        [SerializeField] private float movePeriod = 1;

        [SerializeField] private WalkingStatus _walkingStatus = WalkingStatus.SWIPE_CONTROL;

        [SerializeField] private ParticleSystem characterWave;
        [SerializeField] private AudioSource walkingSoundAudioSource;
        private AttachedJointGroup attachedJointGroup;
        
        /// <summary>
        ///  whether can move
        /// </summary>
        
        public bool CanManualMove
        {
            get;
            set;
        }
        
        public bool validSwipe = false;
        private void Start()
        {
            // register 
            _wadeCharacterController = WADECharacterController.Instance;
            _wadeCharacterController.Mover = this;
            _swipeMoveInput = GetComponent<SwipeMoveInput>();

            attachedJointGroup = GetComponent<AttachedJointGroup>();

            // bind move event
            _swipeMoveInput.SwipeLeftEvent.AddListener(MoveLeft);
            _swipeMoveInput.SwipeRightEvent.AddListener(MoveRight);
        }

        private void Update()
        {
            CharacterMovement();
            CharacterStatusAnimation();
            MoveSwipeValidate();
            print(CanManualMove);
        }

        private void CharacterStatusAnimation()
        {
            if (_walkingStatus == WalkingStatus.FIXED_WALKING)
            {
                _animator.SetBool("Walk", true);
            }

            if (_isWalking)
            {
                walkingSoundAudioSource.volume = Mathf.Lerp(walkingSoundAudioSource.volume, _isWalking ? 1 : 0, 0.1f);
                //vfx
                if (!characterWave.isPlaying)
                {
                    characterWave.Play();
                }
            }
            else
            {
                walkingSoundAudioSource.volume = Mathf.SmoothStep(walkingSoundAudioSource.volume, _isWalking ? 1 : 0, 0.1f);
                //vfx
                if (characterWave.isPlaying)
                {
                    characterWave.Stop();
                }
            }
            
        }

        /// <summary>
        ///  translate function for character movement
        /// </summary>
        private void CharacterMovement()
        {
            if (_walkingStatus != WalkingStatus.FIXED_WALKING)
            {
                _animator.SetBool("Walk", _isWalking);
                if (_isWalking)
                {
                    _timeCounter += Time.deltaTime;
                    transform.Translate(0,0,Time.deltaTime * speed);
                    if (_timeCounter > movePeriod )
                    {
                        UpdateWalingStatus(false, 0);
                    }
                }
            }
        }
        
        /// <summary>
        ///  mouse event controller
        /// </summary>
        private void MoveSwipeValidate()
        {
            
            if (Input.GetMouseButtonDown(0))
            {
                var selected =  DragRigidbodyHelper.Instance.GetObjectFromMouseClick();
                if (selected != null)
                {
                    validSwipe = true;
                }
            }

            if (Input.GetMouseButtonUp(0))
            {
                validSwipe = false;
            }
        }
        
        /// <summary>
        ///  move right event
        /// </summary>
        void MoveRight()
        {
            if(CanManualMove && validSwipe)
            {
                transform.localEulerAngles = new Vector3(0, 270, -180);
                UpdateWalingStatus(true, 0f);
                moveLeft = false;
            }

        }
    
        /// <summary>
        ///   update waling status with time counter
        /// </summary>
        /// <param name="isWalking"></param>
        private void UpdateWalingStatus(bool isWalking, float timeCounter = 0f)
        {
            _timeCounter = timeCounter;
            _isWalking = isWalking;
        }

        /// <summary>
        ///  push back position
        /// </summary>
        /// <param name="backPosX"></param>
        public void PushBack(float backPosX)
        {
            UpdateWalingStatus(false, 0);
            transform.DOMoveX(backPosX, 1f, false).SetEase(Ease.OutElastic);
        }

        public void StopMove()
        {
            //todo: 这个好像不对  CanManualMove在拖拽物体之后自动变回了true
            UpdateWalingStatus(false, 0);
            //_wadeCharacterController.CanManualMove = false;
            CanManualMove = false;
            _walkingStatus = WalkingStatus.BLOCKED;
        }

        public void ResumeMove()
        {
            //todo: 这个好像不对 CanManualMove在拖拽物体之后自动变回了true
            //_wadeCharacterController.CanManualMove = true;
            CanManualMove = true;
            _walkingStatus = WalkingStatus.SWIPE_CONTROL;
        }

        
        /// <summary>
        ///  move in x direction based on do tween - linear speed
        /// </summary>
        /// <param name="destination"></param>
        /// <param name="moveSpeed"> -1 : default useless value</param>
        public void MoveToInX(Vector3 destination, float moveSpeed = -1)
        {
            moveSpeed = moveSpeed > 0 ? moveSpeed : speed;
            var duration = Mathf.Abs(destination.x - transform.position.x) / moveSpeed;
            transform.DOMoveX(destination.x, duration).SetEase(Ease.Linear)
                .OnComplete(() => 
                {
                    _wadeCharacterController.CanManualMove = true;
                    _walkingStatus = WalkingStatus.SWIPE_CONTROL;
                    UpdateWalingStatus(false, 0);
                }).OnStart(() =>
                {
                    _wadeCharacterController.CanManualMove = false;
                    UpdateWalingStatus(true, 0);
                    _walkingStatus = WalkingStatus.FIXED_WALKING;
                });
        }
        
        public void MoveToInXY(Vector3 destination, float moveSpeed = -1)
        {
            moveSpeed = moveSpeed > 0 ? moveSpeed : speed;
            var duration = Mathf.Abs((destination - transform.position).magnitude) / moveSpeed;
            transform.DOMove(new Vector3(destination.x,destination.y,transform.position.z), duration).SetEase(Ease.Linear)
                .OnComplete(() => 
                {
                    _wadeCharacterController.CanManualMove = true;
                    _walkingStatus = WalkingStatus.SWIPE_CONTROL;
                    UpdateWalingStatus(false, 0);
                }).OnStart(() =>
                {
                    _wadeCharacterController.CanManualMove = false;
                    UpdateWalingStatus(true, 0);
                    _walkingStatus = WalkingStatus.FIXED_WALKING;
                });
        }

        #region moved
        
        // left =  ( world.x < 0)
        void MoveLeft()
        {
            if(CanManualMove && validSwipe)
            {
                //transform.localEulerAngles = new Vector3(0, 90, -180);
                //UpdateWalingStatus(true, 0);
                attachedJointGroup.DoJointPinAnimation_MoveBackwardFailed();
                UpdateWalingStatus(false, 0);
            }
        }
        
        bool FacingRight()
        {
            return Mathf.Abs(transform.localEulerAngles.y - 90) < 1f;
        }
        
        void ResetAnimation()
        {
            _animator.SetBool("Walk",false);
        }
        #endregion
    }
    
    
    public enum WalkingStatus
    {
        SWIPE_CONTROL,
        FIXED_WALKING,
        BLOCKED,
    }
}
