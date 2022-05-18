using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.Character_wade;
using WADE.Codes_wade.SoundSystem_wade;
using Random = UnityEngine.Random;

namespace WADE.Codes.Triggers
{
    public class ChangeColorEvent : MonoBehaviour
    {
        [SerializeField]private bool isColored = true;
        [SerializeField]private GameObject ColorProcessingGlobal;

        [SerializeField]private GameObject BWProcessing;

        [SerializeField] private GameObject Ocean_Plane;
        [SerializeField] private GameObject Ocean_Upper;

        [SerializeField] private Material Ocean_Plane_Material;
        [SerializeField] private Material Ocean_Upper_Material;
        [SerializeField] private Material Ocean_Plane_AfterMaterial;
        [SerializeField] private Material Ocean_Upper_AfterMaterial;

        [SerializeField] private GameObject SpaceBg;

        [SerializeField] private GameObject lightOri;
        [SerializeField] private GameObject lightAfter;

        [SerializeField] private SoundEventAsset changeToSpaceSound;
        [SerializeField] private SoundEventAsset changeBackSound;

        [SerializeField] private CameraFilterPack_NewGlitch3 _glitch1;

        [SerializeField] private GameObject humanMesh;
        [SerializeField] private GameObject spacesuitMesh;
        [SerializeField] private GameObject spacesuitBackpackMesh;

        private float glitchCount = 0;
        private float glitchCountLimitCurrent = 1f;
        private float glitchCountLimitMax = 15f;
        private float glitchCountLimitMin = 5f;
        private float glitchPeriodMax = 0.8f;
        private float glitchPeriodMin = 0.2f;

        private AudioSource noiseAudioSource;
        // Start is called before the first frame update
        void Start()
        {
            noiseAudioSource = GetComponent<AudioSource>();
        }

        // Update is called once per frame
        void Update()
        {
            if (glitchCount < glitchCountLimitCurrent)
            {
                glitchCount += Time.deltaTime;
            }
            else
            {
                glitchCount = 0;
                ShowGlitch(Random.Range(glitchPeriodMin,glitchPeriodMax));
                glitchCountLimitCurrent = Random.Range(glitchCountLimitMin, glitchCountLimitMax);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            var character =  other.GetComponent<WADECharacterController>();
            if (character != null)
            {
                if (character.Mover.movementToward == MovementToward.Right)
                {
                    ChangeColor(false);
                }
                else if(character.Mover.movementToward == MovementToward.Left)
                {
                    ChangeColor(true);
                }
                
            }
        
        }

        public void ChangeColor(bool _isColored)
        {
            if (_isColored == isColored) return;
            HideGlith();
            isColored = _isColored;
            HideGlith();
            if (_isColored)
            {
                ChangePostProcessingAndMaterial();
                //sfx
                SoundManager.PlayAudio(changeBackSound, transform);
                
                humanMesh.SetActive(true);
                spacesuitMesh.SetActive(false);
                spacesuitBackpackMesh.SetActive(false);

                
                
            }
            else
            {
                ChangeBackPostProcessingAndMaterial();
                //sfx
                SoundManager.PlayAudio(changeToSpaceSound, transform);
                
                humanMesh.SetActive(false);
                spacesuitMesh.SetActive(true);
                spacesuitBackpackMesh.SetActive(true);

            }
        }

        void ChangePostProcessingAndMaterial()
        {
            
            //change pp
            ColorProcessingGlobal.SetActive(true);
            BWProcessing.SetActive(false);
            //change fog
            RenderSettings.fogColor = new Color(121f/255f,147f/255f,173f/255f,1f);
            RenderSettings.fogDensity = 0.05f;
            //change mat
            Ocean_Plane.GetComponent<MeshRenderer>().material = Ocean_Plane_Material;
            Ocean_Upper.GetComponent<MeshRenderer>().material = Ocean_Upper_Material;
            //hide space bg
            SpaceBg.SetActive(false);
            //change light
            lightOri.SetActive(true);
            lightAfter.SetActive(false);
            
            
        }

        void ChangeBackPostProcessingAndMaterial()
        {
            //change pp
            ColorProcessingGlobal.SetActive(false);
            BWProcessing.SetActive(true);
            //change fog
            RenderSettings.fogColor = new Color(17f/255f,17f/255f,17f/255f,1f);
            RenderSettings.fogDensity = 0.1f;
            //change mat
            Ocean_Plane.GetComponent<MeshRenderer>().material = Ocean_Plane_AfterMaterial;
            Ocean_Upper.GetComponent<MeshRenderer>().material = Ocean_Upper_AfterMaterial;
            //show space bg
            SpaceBg.SetActive(true);
                        
            //change light
            lightOri.SetActive(false);
            lightAfter.SetActive(true);

            //gameObject.GetComponent<Collider>().enabled = false;
        }

        public void ShowGlitch(float time)
        {
            if(!isColored)return;
            
            print(time);
            
            //todo: show space suit
            humanMesh.SetActive(false);
            spacesuitMesh.SetActive(true);
            spacesuitBackpackMesh.SetActive(true);
            
            
            _glitch1.enabled = true;

            //ChangeBackPostProcessingAndMaterial();
            noiseAudioSource.pitch = Random.Range(0.85f, 1f);
            noiseAudioSource.volume = 0.3f;


            StartCoroutine(DelayToEndGlitch(time));
            
        }

        public void HideGlith()
        {
            if(!isColored)return;
            
            //todo: hide space suit
            humanMesh.SetActive(true);
            spacesuitMesh.SetActive(false);
            spacesuitBackpackMesh.SetActive(false);

            noiseAudioSource.volume = 0;
            
            _glitch1.enabled = false;
            //ChangePostProcessingAndMaterial();
        }

        IEnumerator DelayToEndGlitch(float delay)
        {

            yield return new WaitForSeconds(delay);
            HideGlith();

        }
    }
}

