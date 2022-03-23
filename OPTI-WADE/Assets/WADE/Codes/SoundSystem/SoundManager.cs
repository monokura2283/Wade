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
            PlayAudio(soundAsset,-1f,sourceTransform);
        }
        public static void PlayAudio(SoundEventAsset soundAsset, float volume, Transform sourceTransform = null)
        {
            PlayAudio(soundAsset,sourceTransform,volume, -1, false, false, 0f, 0f, -1f);
        }  
        public static void PlayAudioWithFixedPitch(SoundEventAsset soundAsset, float fixedPitch, Transform sourceTransform = null)
        {
            PlayAudio(soundAsset,sourceTransform,-1,fixedPitch, false, false, 0f, 0f, -1f);
        } 
        public static void PlayAudio(SoundEventAsset soundAsset, float volume, float pitch, bool loop, Transform sourceTransform = null)
        {
            PlayAudio(soundAsset,sourceTransform,volume, pitch, loop, false, 0f, 0f, -1f);
        } 
        
        public static void PlayAudio(SoundEventAsset soundAsset,  Transform sourceTransform, float volume, float pitch, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds)
        {
            PrepareSoundAudio(soundAsset,sourceTransform,volume, loop, persist, fadeInSeconds, fadeOutSeconds, currentMusicfadeOutSeconds);
            if (volume >= 0 && pitch >= 0)
            {
                soundAsset.Play(volume, pitch);
            }else if (volume >= 0)
            {
                soundAsset.Play(volume, SoundParaType.Volume);
            }else if (pitch >= 0)
            {
                soundAsset.Play(pitch, SoundParaType.Pitch);
            }
            else
            {
                soundAsset.Play();
            }
        }


        #endregion
      
        #region PlayEvent
        public static void PlayAudio(string eventAssetPath, Transform sourceTransform = null)
        {
            PlayAudio(eventAssetPath, -1, -1, sourceTransform);
        }
        
        public static void PlayAudio(string eventAssetPath, float volume, float fixedPitch, Transform sourceTransform = null)
        { 
            PlayAudio(eventAssetPath,sourceTransform,volume, fixedPitch,false, false, 0f, 0f, -1f);
        } 
        
        public static void PlayAudio(string eventAssetPath, Transform sourceTransform, float volume, float pitch, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds)
        {
            var fullPath= Path.Combine(soundBankResourceFolder, eventAssetPath);
            Debug.Log($"load sound asset from {fullPath} ");
            var soundAsset=  Resources.Load<SoundEventAsset>(fullPath);
            if (soundAsset != null)
            {
                PlayAudio(soundAsset,sourceTransform,volume, pitch, loop, persist, fadeInSeconds, fadeOutSeconds, currentMusicfadeOutSeconds);
            }
        }
      
        #endregion
        #region Set AudioSource

        // public static void SetSoundAssetRandomPitch(SoundEventAsset soundEventAsset, Vector2 randomPitchRange)
        // {
        //     SetSoundAssetRandomPitch(soundEventAsset, true, randomPitchRange);
        // }
        //
        // public static void SetSoundAssetRandomVol(SoundEventAsset soundEventAsset, Vector2 randomVolumeRange)
        // {
        //     SetSoundAssetRandomVol(soundEventAsset, true, randomVolumeRange);
        // }
        
        /// <summary>
        ///  Set random Properties for sound assets 
        /// </summary>
        /// <param name="soundEventAsset"> sound assets</param>
        /// <param name="isRandomVolume">random status</param>
        /// <param name="randomVolumeRange">a vector2 [min , max]</param>
        /// <param name="isRandomPitch">random status </param>
        /// <param name="randomPitchRange">a vector2 [min, max]</param>
        // public static void SetSoundAsset(SoundEventAsset soundEventAsset, bool isRandomVolume , Vector2 randomVolumeRange,
        //     bool isRandomPitch,  Vector2 randomPitchRange)
        // {
        //     if (soundEventAsset != null)
        //     {
        //         soundEventAsset.isRandomVolume = isRandomVolume;
        //         soundEventAsset.isRandomPitch = isRandomPitch;
        //         soundEventAsset.randomVolumeRange = randomVolumeRange;
        //         soundEventAsset.randomPitchRange = randomPitchRange;
        //     }
        // }
        //
        // public static void SetSoundAssetRandomVol(SoundEventAsset soundEventAsset, bool isRandomVolume, Vector2 randomValueRange)
        // {
        //     if (soundEventAsset != null)
        //     {
        //         SetSoundAsset(soundEventAsset, isRandomVolume, randomValueRange,
        //             soundEventAsset.isRandomPitch,
        //             soundEventAsset.randomPitchRange);
        //     }
        // } 
        //
        // public static void SetSoundAssetRandomPitch(SoundEventAsset soundEventAsset, bool isRandomPitch, Vector2 randomPitchRange)
        // {
        //     if (soundEventAsset != null)
        //     {
        //         SetSoundAsset(soundEventAsset, isRandomPitch, randomPitchRange,
        //             soundEventAsset.isRandomPitch,
        //             soundEventAsset.randomPitchRange);
        //     }
        // }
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
            {
                soundEventAsset._soundSource = new SoundSource(loop, persist, volume, fadeInSeconds, fadeOutSeconds, sourceTransform);
            }
        }

        #endregion

    }
}
