using DG.Tweening;
using Lean.Touch;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using WADE.Codes;
using WADE.Codes.CameraMrg;
using WADE.Codes.Character;
using WADE.Codes.InputMrg;
using WADE.Codes_wade.Helpers_wade;
using WADE.Codes_wade.InputMrg_wade;

namespace WADE.Codes_wade.Character_wade
{
    public class CharacterMove : MonoBehaviour
    {
        [SerializeField] private float speed = 0.6f;
        private WADECharacterController _wadeCharacterController;
        private SwipeMoveInput _swipeMoveInput;
        public Animator _animator;
        
        [SerializeField] private bool _isWalking = false;
        [SerializeField] private float _timeCounter = 0;
        [SerializeField] private float movePeriod = 1;

        private WalkingAnimationStatus walkingAnimationStatus = WalkingAnimationStatus.SWIPE_CONTROL;
        [SerializeField] public MovementToward movementToward = MovementToward.Right;
        [SerializeField] private ParticleSystem characterWave;
        [SerializeField] private AudioSource walkingSoundAudioSource;
        public AttachedJointGroup attachedJointGroup;

        private float outWaterHeight = 1.8f;


        /// <summary>
        ///  whether can move
        /// </summary>
        public bool CanManualMove;
        
        
        public bool CanManualTurn
        {
            get;
            set;
        }
        
        
        public bool validSwipe = false;

        public UnityEvent<WADECharacterController> RoatationCallBack 
            = new UnityEvent<WADECharacterController>();
        
        private void Start()
        {
            // register 
            _wadeCharacterController = WADECharacterController.Instance;
            _wadeCharacterController.Mover = this;
            _swipeMoveInput = WADEGameMain.Instance.GetComponent<SwipeMoveInput>();
            attachedJointGroup = GetComponent<AttachedJointGroup>();
            CanManualMove = true;
            // bind move event
            _swipeMoveInput.SwipeLeftEvent.AddListener(OnMoveLeft);
            _swipeMoveInput.SwipeRightEvent.AddListener(OnMoveRight);
        }

        private void Update()
        {
            CharacterMovement();
            CharacterStatusAnimation();
        }

        private void CharacterStatusAnimation()
        {
            if (walkingAnimationStatus == WalkingAnimationStatus.FIXED_WALKING)
            {
                _animator.SetBool("Walk", true);
            }

            if (_isWalking)
            {
                if (outWaterHeight < transform.position.y)//stop sound if out of water
                {
                    walkingSoundAudioSource.volume = Mathf.Lerp(walkingSoundAudioSource.volume, 0, 0.1f);
                }
                else
                {
                    walkingSoundAudioSource.volume = Mathf.Lerp(walkingSoundAudioSource.volume, _isWalking ? 1 : 0, 0.1f);
                }
                
                //vfx
                if (outWaterHeight >= transform.position.y)
                {
                    
                    if (!characterWave.isPlaying)
                    {
                        characterWave.Play();
                    }
                }
                else if(characterWave.isPlaying)
                {
                    characterWave.Stop();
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
            if (walkingAnimationStatus != WalkingAnimationStatus.FIXED_WALKING)
            {
                _animator.SetBool("Walk", _isWalking);
                if (_isWalking)
                {
                    transform.Translate(0,0,Time.deltaTime * speed);
                    _timeCounter += Time.deltaTime;
                    if (_timeCounter > movePeriod )
                    {
                        UpdateWalingStatus(false, 0);
                    }
                }
            }
        }
        
        
        protected virtual void OnEnable()
        {
            // Hook into the events we need
            LeanTouch.OnFingerDown  += OnFingerDown;
            LeanTouch.OnFingerUp  += OnFingerUp;
        }

        private void OnFingerDown(LeanFinger obj)
        {
            
        }

        private void OnFingerUp(LeanFinger obj)
        {
            attachedJointGroup.DoBackToOriginal();
        }

        protected virtual void OnDisable()
        {
            // Unhook the events
            LeanTouch.OnFingerDown  -= OnFingerDown;
            LeanTouch.OnFingerUp  -= OnFingerUp;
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
                    walkingAnimationStatus = WalkingAnimationStatus.SWIPE_CONTROL;
                    UpdateWalingStatus(false, 0);
                }).OnStart(() =>
                {
                    _wadeCharacterController.CanManualMove = false;
                    UpdateWalingStatus(true, 0);
                    walkingAnimationStatus = WalkingAnimationStatus.FIXED_WALKING;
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
                    walkingAnimationStatus = WalkingAnimationStatus.SWIPE_CONTROL;
                    UpdateWalingStatus(false, 0);
                }).OnStart(() =>
                {
                    _wadeCharacterController.CanManualMove = false;
                    UpdateWalingStatus(true, 0);
                    walkingAnimationStatus = WalkingAnimationStatus.FIXED_WALKING;
                });
        }

        #region movement
      
        public void DisableMovement(bool stopImmediately = true)
        {
            _swipeMoveInput.SwipeRightEvent.RemoveListener(OnMoveRight);
            _swipeMoveInput.SwipeLeftEvent.RemoveListener(OnMoveLeft);
            if (stopImmediately)
            {
                UpdateWalingStatus(false, 0);
            }
        }

        public void EnableMovement()
        {
            _swipeMoveInput.SwipeRightEvent.AddListener(OnMoveRight);
            _swipeMoveInput.SwipeLeftEvent.AddListener(OnMoveLeft);
        }
       
        
        
        private bool isTurning = false;
        /// <summary>
        ///  move right event
        /// </summary>
        void OnMoveRight(Vector2 deltaScreenPosition)
        {
            // text.text = $"left: valid : {validSwipe} manual : {CanManualMove}  _ {walkingAnimationStatus.ToString()}";
            if(!CanManualMove || walkingAnimationStatus == WalkingAnimationStatus.FIXED_WALKING) return;
            
            if (movementToward == MovementToward.Right && !isTurning)
            { attachedJointGroup.DoBackToOriginal();
               transform.localEulerAngles = new Vector3(0, 270, -180);
               UpdateWalingStatus(true, 0f);
            }
            else if (movementToward == MovementToward.Left)
            {
                if (CanManualTurn)
                {
                    isTurning = true;
                    ChangeMoveDirection(MovementToward.Right);
                    VirtualCamCtrl.Instance.ChangeToRightOffsetCamera();
                }
                else
                {
                    MoveBackwardFailed();
                    UpdateWalingStatus(false, 0);
                }
            }
        }
        
        void OnMoveLeft(Vector2 deltaScreenPosition)
        {
            if(!CanManualMove  || walkingAnimationStatus == WalkingAnimationStatus.FIXED_WALKING) return;
            
            if (movementToward == MovementToward.Right)
            {
                if (CanManualTurn)
                {
                    isTurning = true;
                    ChangeMoveDirection(MovementToward.Left);
                    VirtualCamCtrl.Instance.ChangeToLeftOffsetCamera();
                }
                else
                {
                    MoveBackwardFailed();
                    UpdateWalingStatus(false, 0);
                }
            }
            else if(movementToward == MovementToward.Left && !isTurning)
            {
                attachedJointGroup.DoBackToOriginal();
                transform.localEulerAngles = new Vector3(0, 90, -180);
                UpdateWalingStatus(true, 0f);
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


        
        public void ChangeMoveDirection(MovementToward type)
        {
            movementToward = type;
            if (movementToward == MovementToward.Left)
            {
                
                
                transform.DOLocalRotate(new Vector3(0, 90f, -180f), 0.5f).SetEase(Ease.OutQuad)
                    .OnComplete(() => 
                    {
                        isTurning = false;
                        _wadeCharacterController.CanManualMove = true;
                        walkingAnimationStatus = WalkingAnimationStatus.SWIPE_CONTROL;
                        UpdateWalingStatus(false, 0);
                        RoatationCallBack?.Invoke(_wadeCharacterController);
                    }).OnStart(() =>
                    {
                        isTurning = true;
                        _wadeCharacterController.CanManualMove = false;
                        UpdateWalingStatus(true, 0);
                        walkingAnimationStatus = WalkingAnimationStatus.FIXED_WALKING;
                    });
            }
            else
            {
                transform.DOLocalRotate(new Vector3(0, -90f, -180f), 0.5f).SetEase(Ease.OutQuad)
                    .OnComplete(() => 
                    {
                        isTurning = false;
                        _wadeCharacterController.CanManualMove = true;
                        walkingAnimationStatus = WalkingAnimationStatus.SWIPE_CONTROL;
                        UpdateWalingStatus(false, 0);
                        RoatationCallBack?.Invoke(_wadeCharacterController);
                    }).OnStart(() =>
                    {
                        isTurning = true;
                        _wadeCharacterController.CanManualMove = false;
                        UpdateWalingStatus(true, 0);
                        walkingAnimationStatus = WalkingAnimationStatus.FIXED_WALKING;
                    });
            }
        }
        
        #endregion

        #region Tween Animation
        public void MoveForwardFailed(){
            if(!CanManualMove  || walkingAnimationStatus == WalkingAnimationStatus.FIXED_WALKING) return;
            attachedJointGroup.DoJointPinAnimationMoveForwardFailed();
        }
        
        public void MoveBackwardFailed(){
            if(!CanManualMove  || walkingAnimationStatus == WalkingAnimationStatus.FIXED_WALKING) return;
            attachedJointGroup.DoJointPinAnimationMoveBackwardFailed();
        }
        
        public void MoveForwardTrapped(){
            if(!CanManualMove  || walkingAnimationStatus == WalkingAnimationStatus.FIXED_WALKING) return;
            attachedJointGroup.DoJointPinAnimationMoveForwardTrapped();
        }
        
        public void MoveBackwardTrapped(){
            if(!CanManualMove  || walkingAnimationStatus == WalkingAnimationStatus.FIXED_WALKING) return;
            attachedJointGroup.DoJointPinAnimationMoveBackwardTrapped();
        }
        

        #endregion

        #region PositionHelper

        /// <summary>
        ///  push back position
        /// </summary>
        /// <param name="backPosX"></param>
        public void PushBack(float backPosX)
        {
            UpdateWalingStatus(false, 0);
            transform.DOMoveX(backPosX, 1f, false).SetEase(Ease.OutElastic);
        }


        #endregion
        
    }
    
    
    public enum WalkingAnimationStatus
    {
        SWIPE_CONTROL,
        FIXED_WALKING,
    }

    public enum MovementToward
    {
        Left,
        Right
    }
}
