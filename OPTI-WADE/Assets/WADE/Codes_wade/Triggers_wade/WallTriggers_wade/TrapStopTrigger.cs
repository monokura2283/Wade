using System;
using UnityEngine;
using WADE.Codes;
using WADE.Codes.Character;
using WADE.Codes.Gameplay;
using WADE.Codes.InputMrg;
using WADE.Codes_wade.Character_wade;
using WADE.Codes_wade.Gameplay_wade;
using WADE.Codes_wade.InputMrg_wade;

namespace WADE.Codes_wade.Triggers_wade.WallTriggers_wade
{
    [RequireComponent(typeof(Collider))]
    public class TrapStopTrigger : MonoBehaviour
    {
        
        private SwipeMoveInput _swipe;
        private WADECharacterController _player;
        private WADEGameMain _gameMain;
        
        private bool notAdded = true;
        public GameStageType BindedGameStageType;
        public Predicate<BaseGameStage> IsStageClear;

        private void Start()
        {
            //find the swipe controller
            _swipe = WADEGameMain.Instance.GetComponent<SwipeMoveInput>();
            _gameMain = WADEGameMain.Instance;
            // bind events
            InitializeEvent();
        }

        private void OnTriggerEnter(Collider other)
        {
            // first set not moving
            if (_player == null)
            {
                _player = WADEGameMain.Instance.WadeCharacterController;
            }

            if (other.transform.GetComponent<CharacterMove>() != null)
            {
                _player.Mover.DisableMovement(false);
                AddSwipeEvents();
            }
        }

        //todo: need to be called when stage is cleared
        public void ResumePlayer()
        {
            // first set not moving
            if (_player == null)
            {
                _player = WADEGameMain.Instance.WadeCharacterController;
            }
            //resume player 
            _player.Mover.EnableMovement();
            Destroy(gameObject);
        }

        #region Events

        private void OnSwipeREvent(Vector2 screenDelta)
        {
            _player.Mover.MoveForwardTrapped();
        } 
        
        private void OnSwipeLEvent(Vector2 screenDelta)
        {
            _player.Mover.MoveBackwardTrapped();
        }


        #endregion

        #region Handle Events

        private void AddSwipeEvents()
        {
            if (notAdded)
            {
                _swipe.SwipeRightEvent.AddListener(OnSwipeREvent);
                _swipe.SwipeLeftEvent.AddListener(OnSwipeLEvent);
                notAdded = false;
            }
        }


        /// <summary>
        ///  check clear if the stage is cleared
        /// </summary>
        private void InitializeEvent()
        {
            if (BindedGameStageType != GameStageType.NONE)
            {
                IsStageClear = stage => stage.IsStageCleared();
            }
        }
        
        #endregion
      
        #region Clean

        private void OnDestroy()
        {
            CleanAllEvents();
        }
        private void OnDisable()
        {
            CleanAllEvents();
        }

        void CleanAllEvents()
        {
            _swipe.SwipeRightEvent.RemoveListener(OnSwipeREvent);
            _swipe.SwipeLeftEvent.RemoveListener(OnSwipeLEvent);
        }

        #endregion
    }
}
