using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Forrest.Codes.Util.MessageManager;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.SoundSystem
{
    public class SoundManager : MonoBehaviourSingleton<SoundManager>
    {
        [Header("Resources下 soundbank文件夹")] [SerializeField]
        private static string soundBankResourceFolder = "WADESounds/Bank";
        private Dictionary<string, SoundEventAsset> _soundEventAssetsDictionary = null;

        #region Mono
        private void Start()
        {
        }
        #endregion

        #region Play Function
        public static void PlayAudio(SoundEventAsset soundAsset, Transform sourceTransform = null)
        { 
            PlayAudio(soundAsset,1f,sourceTransform);
        }
        public static void PlayAudio(SoundEventAsset soundAsset, float volume, Transform sourceTransform = null)
        { 
            PlayAudio(soundAsset,sourceTransform,volume, false, false, 0f, 0f, -1f);
        } 
        
        public static void PlayAudio(SoundEventAsset soundAsset,  Transform sourceTransform, float volume, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds)
        {
            PrepareSoundAudio(soundAsset,sourceTransform,volume, loop, persist, fadeInSeconds, fadeOutSeconds, currentMusicfadeOutSeconds);
            soundAsset.Play();
        }


        #endregion
      
        #region PlayEvent
        public static void PlayAudio(string eventAssetPath, Transform sourceTransform = null)
        {
            PlayAudio(eventAssetPath, 1, sourceTransform);
        }
        
        public static void PlayAudio(string eventAssetPath, float volume, Transform sourceTransform = null)
        { 
            PlayAudio(eventAssetPath,sourceTransform,volume, false, false, 0f, 0f, -1f);
        } 
        
        public static void PlayAudio(string eventAssetPath, Transform sourceTransform, float volume, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds)
        {
            var fullPath= Path.Combine(soundBankResourceFolder, eventAssetPath);
            Debug.Log($"load sound asset from {fullPath} ");
            var soundAsset=  Resources.Load<SoundEventAsset>(fullPath);
            if (soundAsset != null)
            {
                PlayAudio(soundAsset,sourceTransform,volume, loop, persist, fadeInSeconds, fadeOutSeconds, currentMusicfadeOutSeconds);
            }
        }
      
        #endregion
   
        public void AddSoundEvents(string soundEventName)
        {
           
        }  
        
        public void AddSoundEvents(string soundEventName, SoundEventAsset asset)
        {
            
        }

        #region Prepare Sound Asset 

      
        private static void PrepareSoundAudio(SoundEventAsset soundEventAsset,Transform sourceTransform, float volume, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds)
        {
            if (soundEventAsset._soundSource == null || soundEventAsset._soundSource.AudioSource == null)
            {
                soundEventAsset._soundSource = new SoundSource(loop, persist, volume, fadeInSeconds, fadeOutSeconds, sourceTransform);
            }
        }

        #endregion

    }
}
