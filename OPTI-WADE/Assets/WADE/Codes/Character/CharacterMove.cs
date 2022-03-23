using DG.Tweening;
using UnityEngine;
using WADE.Codes.Helpers;
using WADE.Codes.InputMrg;

namespace WADE.Codes.Character
{
    public class CharacterMove : MonoBehaviour
    {
        [SerializeField] private float speed = 0.6f;
        private WADECharacterController _wadeCharacterController;
        private SwipeMoveInput _swipeMoveInput;
        public Animator _animator;
        [SerializeField] private bool isWalking = false;
        private bool moveLeft = true;
        [SerializeField] private float timeCounter = 0;
        [SerializeField] private float movePeriod = 1;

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

            // bind move event
            //_swipeMoveInput.SwipeLeftEvent.AddListener(MoveLeft);
            _swipeMoveInput.SwipeRightEvent.AddListener(MoveRight);
        }

        private void Update()
        {
            CharacterMovement();
            MoveSwipeValidate();
        }
        
        /// <summary>
        ///  translate function for character movement
        /// </summary>
        private void CharacterMovement()
        {
            _animator.SetBool("Walk", isWalking);
            if (isWalking)
            {
                timeCounter += Time.deltaTime;
                Vector3 move = moveLeft ? Vector3.right : Vector3.left;
                transform.Translate(0,0,Time.deltaTime * speed);
                if (timeCounter > movePeriod)
                {
                    isWalking = false;
                    timeCounter = 0;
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
                var selected =  DragRigidbodyHelper.Instance.GetRigidbodyFromMouseClick();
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
            if(WADEGameMain.Instance.characterInteractable && validSwipe)
            {
                transform.localEulerAngles = new Vector3(0, 270, -180);
                timeCounter = 0;
                isWalking = true;
                moveLeft = false;
            }
        }

        /// <summary>
        ///  push back position
        /// </summary>
        /// <param name="backPosX"></param>
        public void PushBack(float backPosX)
        {
            isWalking = false;
            timeCounter = 0;
            transform.DOMoveX(backPosX, 1f, false).SetEase(Ease.OutElastic);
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
            transform.DOMoveX(destination.x, duration).OnComplete(() =>
            {
                _wadeCharacterController.CanManualMove = true;
                isWalking = false;
            }).OnStart(() =>
            {
                _wadeCharacterController.CanManualMove = false;
                isWalking = true;
            });
        }

        #region moved
        
        // left =  ( world.x < 0)
        void MoveLeft()
        {
            if(WADEGameMain.Instance.characterInteractable && validSwipe)
            {
                transform.localEulerAngles = new Vector3(0, 90, -180);
                isWalking = true;
                moveLeft = true;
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
}
