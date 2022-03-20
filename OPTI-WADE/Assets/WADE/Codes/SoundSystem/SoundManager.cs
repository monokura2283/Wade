using System;
using System.Collections.Generic;
using System.Linq;
using Forrest.Codes.Util.MessageManager;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.SoundSystem
{
    public class SoundManager : MonoBehaviourSingleton<SoundManager>
    {
      
        public static void PlayAudio(SoundEventAsset soundEvent, Transform sourceTransform = null)
        {
            PrepareSoundAudio(soundEvent);
            soundEvent.Play();
        }

        public static void PlayAudio(string soundEvent,float volume, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds, Transform sourceTransform)
        {
                
        }
        
        
        private static void PlayAudio(SoundEventAsset soundAsset, float volume, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds, Transform sourceTransform)
        {
        }
        

        public void AddSoundEvents(string soundEventName)
        {
           
        }  
        
        public void AddSoundEvents(string soundEventName, SoundEventAsset asset)
        {
            
        }


        public static void PrepareSoundAudio(SoundEventAsset soundEventAsset)
        {
             PrepareSoundAudio(soundEventAsset,  1f, false, false, 0f, 0f, -1f, null);
        }

        private static void PrepareSoundAudio(SoundEventAsset soundEventAsset, float volume, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds, Transform sourceTransform)
        {
            if (soundEventAsset._soundSource == null || soundEventAsset._soundSource.AudioSource == null)
            {
                soundEventAsset._soundSource = new SoundSource(loop, persist, volume, fadeInSeconds, fadeOutSeconds, sourceTransform);
            }
        }
      
    }
}
