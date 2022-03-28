using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.SoundSystem;

namespace WADE.Codes.Triggers.WallTriggers
{
    [RequireComponent(typeof(Collider))]
    
    
    
    
    public class StopTrigger : MonoBehaviour
    {
        [SerializeField]private ParticleSystem fogParticleSystem;
        [SerializeField]private SoundEventAsset fogClearSoundEvent;

        private void Update()
        {
            //test
            if (Input.GetKeyDown(KeyCode.O))
            {
                Disappear();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            // check character
            var character = other.GetComponent<WADECharacterController>();
            if (character != null)
            {
                character.Mover.StopMove();
            }
        }

        public void Disappear()
        {
            //sfx
            SoundManager.PlayAudio(fogClearSoundEvent);

            var _em = fogParticleSystem.emission;
            _em.enabled = false;
            GetComponent<Collider>().enabled = false;
            
            Destroy(gameObject,fogParticleSystem.main.duration);
        }
    }
}
