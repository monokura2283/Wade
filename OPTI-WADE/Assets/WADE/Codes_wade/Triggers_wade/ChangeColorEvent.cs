using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.Character_wade;
using WADE.Codes_wade.SoundSystem_wade;

namespace WADE.Codes.Triggers
{
    public class ChangeColorEvent : MonoBehaviour
    {
        private bool isColored = true;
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
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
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
            isColored = _isColored;
            if (_isColored)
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
                //sfx
                SoundManager.PlayAudio(changeBackSound, transform);
                
                //change light
                lightOri.SetActive(true);
                lightAfter.SetActive(false);
            }
            else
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
                //sfx
                SoundManager.PlayAudio(changeToSpaceSound, transform);
            
                //change light
                lightOri.SetActive(false);
                lightAfter.SetActive(true);
            
                //gameObject.GetComponent<Collider>().enabled = false;
            }
            
            
            
        }
    }
}

