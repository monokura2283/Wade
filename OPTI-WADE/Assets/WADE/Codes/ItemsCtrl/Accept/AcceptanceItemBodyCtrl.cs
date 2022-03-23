using System.Collections;
using UnityEngine;
using WADE.Codes.Character;

namespace WADE.Codes.ItemsCtrl.Accept
{
    public class AcceptanceItemBodyCtrl : MonoBehaviour
    {
        #region component
        private Rigidbody _rigidbody;
        private Collider _collider;
        private WADECharacterController _player;
        private MeshRenderer _meshRenderer;
        #endregion

        #region attached component
        [SerializeField] private Transform pushBackPositionMark;
        [SerializeField] private ParticleSystem absorbParticles;
        #endregion
        
        [SerializeField]private float distortionOri = 0f;
        [SerializeField]private float distortionAfter = 0.01f;
        [SerializeField]private float distortionEnd = 0.2f;
    
        
        
        public bool isShaking = false;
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
            if (!isShaking)
            {
                _meshRenderer.material.SetFloat("_Distortion", distortionOri);
                _meshRenderer.material.SetFloat("_Dithering", 0f);
                _meshRenderer.material.SetFloat("_FadeToWhite", 0f);
            }

            if (isShaking)
            {
                var calculatedDistortion =
                    timeCount / holdingTimeLimit * (distortionEnd - distortionAfter) + distortionAfter;
                var calculatedDithering = timeCount / holdingTimeLimit;
                var calculatedFadeToWhite = timeCount / holdingTimeLimit;
                _meshRenderer.material.SetFloat("_Distortion", calculatedDistortion);
                _meshRenderer.material.SetFloat("_Dithering", calculatedDithering);
                _meshRenderer.material.SetFloat("_FadeToWhite", calculatedFadeToWhite);
            }
        }

        private void UpdateAbsorbStatus()
        {
            if (isShaking && isHolding)
            {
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
                //effect
                var absorbParticlesEmissionModule = absorbParticles.emission;
                absorbParticlesEmissionModule.enabled = false;

                if (timeCount > 0)
                {
                    timeCount -= Time.deltaTime * 5f;
                    timeCount = Mathf.Clamp(timeCount, 0, timeCount);
                }
            }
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
        

        public void StartShaking()
        {
            isShaking = true;
        }

        public void StopShaking()
        {
            isShaking = false;
        }

        void Disappear()
        {
            isDisappeared = true;
            gameObject.SetActive(false);
            //effect
            var absorbParticlesEmissionModule = absorbParticles.emission;
            absorbParticlesEmissionModule.enabled = false;
        }

        // Update is called once per frame
        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.layer == 28)
            {
                //prevent from colliding twice
                disableCollision = true;
                StartCoroutine(DelayToEnableCollision(0.4f));
                Debug.Log("push back");
                _player.Mover.PushBack(pushBackPositionMark.position.x);
            }
        }

        IEnumerator DelayToEnableCollision(float delay)
        {
            yield return new WaitForSeconds(delay);
            disableCollision = false;
        }
    }
}
