using System.Collections;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.SoundSystem;
using DG.Tweening;
using MoreMountains.NiceVibrations;
using WADE.Codes.Gameplay;
using WADE.Codes.SoundCtrl;
using WADE.Codes_wade.SoundSystem_wade;

namespace WADE.Codes.ItemsCtrl.Accept
{
    public class AcceptanceItemBodyCtrl : MonoBehaviour
    {
        [SerializeField]
        public float heartBeatIntensity = 0;
        
        #region component
        private Rigidbody _rigidbody;
        private Collider _collider;
        //private WADECharacterController _player;
        private MeshRenderer _meshRenderer;
        #endregion

        #region attached component
        [SerializeField] private Transform pushBackPositionMark;
        [SerializeField] private ParticleSystem absorbParticles;
        [SerializeField] private BgsControl bgsControl;
        #endregion
        
        #region sfx
        [SerializeField] private SoundEventAsset pushBackSoundEvent;
        [SerializeField] private SoundEventAsset holdingSoundEvent;
        #endregion
        
        [SerializeField]private float distortionOri = 0f;
        [SerializeField]private float distortionAfter = 0.01f;
        [SerializeField]private float distortionEnd = 0.2f;
    

        //todo: apply hold interaction 
        public bool isHolding = false;
        
        private bool disableCollision = false;
        private float timeCount = 0f;
        private float holdingTimeLimit = 3f;
       [SerializeField] private bool isDisappeared = false;  // temp open in inspector for chckeing
    
        // Start is called before the first frame update
        void Start()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
            _meshRenderer =GetComponent<MeshRenderer>();
        }

        private void Update()
        {
        
            if (isDisappeared)
            {
                return;
            }
            UpdateAbsorbStatus();
            UpdateShakingMaterial();           
        }

        void UpdateShakingMaterial()
        {
            var calculatedDistortion =
                timeCount / holdingTimeLimit * (distortionEnd - distortionAfter) + distortionAfter;
            var calculatedDithering = timeCount / holdingTimeLimit;
            var calculatedFadeToWhite = timeCount / holdingTimeLimit;
            _meshRenderer.material.SetFloat("_Distortion", calculatedDistortion);
            _meshRenderer.material.SetFloat("_Dithering", calculatedDithering);
            _meshRenderer.material.SetFloat("_FadeToWhite", calculatedFadeToWhite);
            _meshRenderer.material.SetFloat("_HeartBeatDistortion", 0.04f);
            heartBeatIntensity = bgsControl.GetHeartBeatLoudness();
            if (heartBeatIntensity < 0.3f)
            {
                heartBeatIntensity = 0;
            }
            else
            {
                heartBeatIntensity = 1;
            }
            _meshRenderer.material.SetFloat("_HeartBeatIntensity", heartBeatIntensity);
        }

        private bool absorbing_thisframe = false;
        private bool absrobing_lastframe = false;
        int _holdingSoundIndex;
        private void UpdateAbsorbStatus()
        {
            
            
            
            if (isHolding)
            {
                absorbing_thisframe = true;
                timeCount += Time.deltaTime;
                

                //effect
                var absorbParticlesEmissionModule = absorbParticles.emission;
                absorbParticlesEmissionModule.enabled = true;
                
                

                if (timeCount >= holdingTimeLimit)
                {
                    timeCount = holdingTimeLimit;
                    Disappear();
                }
            }
            else
            {
                absorbing_thisframe = false;
                //effect
                var absorbParticlesEmissionModule = absorbParticles.emission;
                absorbParticlesEmissionModule.enabled = false;

                if (timeCount > 0)
                {
                    timeCount -= Time.deltaTime * 5f;
                    timeCount = Mathf.Clamp(timeCount, 0, timeCount);
                }
            }

            if (!absrobing_lastframe && absorbing_thisframe)
            {
                _holdingSoundIndex = SoundManager.PlayAudio(holdingSoundEvent);//holding
            }
            else if (absrobing_lastframe && !absorbing_thisframe)
            {
                SoundManager.GetSoundSource(holdingSoundEvent, _holdingSoundIndex).AudioSource.DOFade(0, 1.5f);//cancel holding
            }
            absrobing_lastframe = absorbing_thisframe;
        }


        
        /// <summary>
        ///  call by base item ctrl 
        /// </summary>
        public void StartHolding()
        {
            isHolding = true;
        }
         
        /// <summary>
        ///  call by base item ctrl 
        /// </summary>
        public void StopHolding()
        {
            isHolding = false;
        }
        

/*        public void StartShaking()
        {
            isShaking = true;
        }

        public void StopShaking()
        {
            isShaking = false;
        }*/

        void Disappear()
        {
            isDisappeared = true;
            gameObject.SetActive(false);
            //effect
            var absorbParticlesEmissionModule = absorbParticles.emission;
            absorbParticlesEmissionModule.enabled = false;
            //sfx
            SoundManager.GetSoundSource(holdingSoundEvent, _holdingSoundIndex).AudioSource.DOFade(0, 1.5f);//holding complete
        }

        // Update is called once per frame
        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.layer == 28)
            {
                //prevent from colliding twice
                disableCollision = true;
                StartCoroutine(DelayToEnableCollision(0.4f));
                WADECharacterController.Instance.Mover.PushBack(pushBackPositionMark.position.x);
                //sfx
                SoundManager.PlayAudio(pushBackSoundEvent, 4f);
                //VIB
                MMVibrationManager.Haptic(HapticTypes.HeavyImpact);
            }
        }

        public float GetTimerForAbsorbing()
        {
            return timeCount / holdingTimeLimit;
        }

        IEnumerator DelayToEnableCollision(float delay)
        {
            yield return new WaitForSeconds(delay);
            disableCollision = false;
        }
    }
}
