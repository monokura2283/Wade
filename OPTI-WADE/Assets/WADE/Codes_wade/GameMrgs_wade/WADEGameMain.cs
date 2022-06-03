using System;
using UnityEngine;
using WADE.Codes.Bubble;
using WADE.Codes.CameraMrg;
using WADE.Codes.Character;
using WADE.Codes.Core;
using WADE.Codes.GameMrgs;
using WADE.Codes.Gameplay;
using WADE.Codes_wade.Character_wade;

namespace WADE.Codes
{
    
    /// <summary>
    ///  game main controller logic
    /// </summary>
    public class WADEGameMain:MonoBehaviourSingleton<WADEGameMain>
    {
        public BaseGameStage currentStage = null;
        public WADECharacterController _wadeCharacterController;
        
        [SerializeField] private string currentStageName;
        public GameplaySetting _setting;
        public Camera wadeCamera;

        public GameObject _instanceRoot;
        //status
        public bool isCharacterInitialized = false;

        public EnvironmentSetting _WADESetting;
        
        [Header("in editor mode test")]
        public bool isTest;

        public WADECharacterController WadeCharacterController
        {
            get
            {
                return _wadeCharacterController;
            }

            set
            {
                _wadeCharacterController = value;
                isCharacterInitialized = true;
            }
        }

        private SettingManager _settingManager;

        
 
        private void Awake()
        {
            InitializeWADESetting();
        }
        

        private void Start()
        {
            InitializeScene();
        }


        private void Update()
        {
            if (currentStage != null)
            {
                currentStage.Update();
            }
        }

        private void LateUpdate()
        {
            if (currentStage != null)
            {
                currentStage.LateUpdate();
            }
        }

        private void FixedUpdate()
        {
            if (currentStage != null)
            {
                currentStage.LateUpdate();
            }
        }

        private void InitializeScene()
        {          
            if(isTest) return;
            SwitchStage(new DenialGameStage());
            Invoke(nameof(UpdateGravityChange), 1);
        }

        private void UpdateGravityChange()
        {
            Physics.gravity = new Vector3(0, 9.81f, 0);
        }

        public void SwitchStage(BaseGameStage gameStage)
        {
            if (currentStage != null)
            {
                currentStage.OnDisable();
            }
            currentStage = gameStage;
            currentStageName = gameStage.StageName;
            gameStage.InitializeStage();
            gameStage.OnEnable();
        }

        public void SwitchNext()
        {
            currentStage?.SwitchNext();
        }

        #region Gameplay API

        public void ChangeCharacterMovement(MovementToward toward)
        {
            _wadeCharacterController.Mover.ChangeMoveDirection(toward);
        }
    
        /// <summary>
        ///  change project setting
        /// </summary>
        private void InitializeWADESetting()
        {
            _settingManager = new SettingManager(_WADESetting);
            _settingManager.BuildSetting();
        }

        #endregion


        private void OnDisable()
        {
            _settingManager?.ResetDefault();
        }

        private void OnDestroy()
        {
            _settingManager?.ResetDefault();
        }
    }
}
