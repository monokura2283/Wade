using System;
using DG.Tweening;
using Forrest.Codes.Util.MessageManager;
using UnityEngine;
using WADE.Codes;
using WADE.Codes.Character;
using WADE.Codes.Gameplay;
using WADE.Codes.InputMrg;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.Character_wade;
using WADE.Codes_wade.Gameplay_wade;
using WADE.Codes_wade.InputMrg_wade;
using WADE.Codes_wade.SoundSystem_wade;

namespace WADE.Codes_wade.Triggers_wade.WallTriggers_wade
{
    [RequireComponent(typeof(Collider))]
    public class FogStopTrigger : MonoBehaviour
    {
        [SerializeField]private ParticleSystem fogParticleSystem;
        [SerializeField]private SoundEventAsset fogClearSoundEvent;

        private SwipeMoveInput _swipe;
        private WADECharacterController _player;
        private WADEGameMain _gameMain;
        
        private bool notAdded = true;
        public GameStageType BindedGameStageType;
        public Predicate<BaseGameStage> IsStageClear;

        private string eventName = string.Empty;

        private bool hasDisappearred = false;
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
                _player.Mover.DisableMovement();
                AddSwipeEvents();
            }
        }

        private void Disappear()
        {
            if (hasDisappearred)
            {
                return;
            }

            hasDisappearred = true;
            //sfx
            SoundManager.PlayAudio(fogClearSoundEvent);
            //var emission = fogParticleSystem.emission;
            //emission.enabled = false;
            var rd = fogParticleSystem.GetComponent<Renderer>();
            rd.material.DOFade(0, 2f);
            GetComponent<Collider>().enabled = false;

            //resume player
            _player.Mover.EnableMovement();
            Destroy(gameObject,fogParticleSystem.main.duration);
          
        }

        #region Events

        private void OnSwipeREvent(Vector2 screenDelta)
        {
            if (IsStageClear(_gameMain.currentStage))
            {
                Disappear();                
            }
            else
            {
                _player.Mover.MoveForwardFailed();
            }
        } 
        
        private void OnSwipeLEvent(Vector2 screenDelta)
        {
            _player.Mover.MoveBackwardFailed();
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
                eventName = $"REMOVE_FOG_{BindedGameStageType.ToString()}";
                MessageManager.AddListener(eventName, ClearFogMessage);
                IsStageClear = stage => stage.IsStageCleared();
            }
        }


        private void ClearFogMessage(IMessage message)
        {
            Disappear();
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
            MessageManager.RemoveListener(eventName,ClearFogMessage);
        }

        #endregion
    }
}
