using System;
using UnityEngine;
using WADE.Codes.Helpers;
using WADE.Codes.InputMrg;
using DG.Tweening;

namespace WADE.Codes
{
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMove : MonoBehaviour
    {
        [SerializeField]
        private float speed = 0.6f;
        private CharacterController _player;
        private SwipeMoveInput _swipeMoveInput;
        public Animator _animator;
       [SerializeField]
        private bool isWalking = false;
        private bool moveLeft = true;
        [SerializeField]
        private float timeCounter = 0;
        [SerializeField] private float movePeriod = 1;

        public bool validSwipe = false;
        private void Start()
        {
            _player = GetComponent<CharacterController>();
            _swipeMoveInput = GetComponent<SwipeMoveInput>();
            // bind move event
            //_swipeMoveInput.SwipeLeftEvent.AddListener(MoveLeft);
            _swipeMoveInput.SwipeRightEvent.AddListener(MoveRight);
        }

        private void Update()
        {
            _animator.SetBool("Walk", isWalking);
            if (isWalking)
            {
                timeCounter += Time.deltaTime;
                Vector3 move = moveLeft ? Vector3.right : Vector3.left;
               //_player.Move(move  * Time.deltaTime *  speed );
               transform.Translate(0,0,Time.deltaTime * speed);
               if (timeCounter > movePeriod)
               {
                   isWalking = false;
                   timeCounter = 0;
               }
            }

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


        // left =  ( world.x < 0)
        void MoveLeft()
        {
            if(WADEGameMain.Instance.characterInteractable && validSwipe)
            {
                _player.transform.localEulerAngles = new Vector3(0, 90, -180);
                isWalking = true;
                moveLeft = true;
            }
        }

        void MoveRight()
        {
        
            if(WADEGameMain.Instance.characterInteractable && validSwipe)
            {
                _player.transform.localEulerAngles = new Vector3(0, 270, -180);
                timeCounter = 0;
                isWalking = true;
                moveLeft = false;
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

        public void PushBack(float backPosX)
        {
            isWalking = false;
            timeCounter = 0;
            transform.DOMoveX(backPosX, 1f, false).SetEase(Ease.OutElastic);
        }

      
    }
}
