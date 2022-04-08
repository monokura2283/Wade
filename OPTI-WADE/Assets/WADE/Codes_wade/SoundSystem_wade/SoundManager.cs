using System.Collections.Generic;
using System.IO;
using UnityEngine;
using WADE.Codes.Core;
using WADE.Codes.SoundSystem;

namespace WADE.Codes_wade.SoundSystem_wade
{
    public class SoundManager : MonoBehaviourSingleton<SoundManager>
    {
        [Header("Resources下 soundbank文件夹")] [SerializeField]
        private static string soundBankResourceFolder = "WADESounds/Bank";

        public static Dictionary<int, SoundSource> _audioDict = new Dictionary<int, SoundSource>();
        private static Dictionary<int, SoundSource> audioPool = new Dictionary<int, SoundSource>();

        #region Mono

        private void Update()
        {
            UpdateAllAudio(_audioDict);
        }

        #endregion

        #region Play Function
        public static int PlayAudio(SoundEventAsset soundAsset, Transform sourceTransform = null)
        { 
            return PlayAudio(soundAsset,-1f,sourceTransform);
        }
        public static int PlayAudio(SoundEventAsset soundAsset, float volume, Transform sourceTransform = null)
        {
            return PlayAudio(soundAsset,sourceTransform,volume, -1, false, false, 0f, 0f, -1f);
        }  
        public static int PlayAudioWithFixedPitch(SoundEventAsset soundAsset, float fixedPitch, Transform sourceTransform = null)
        {
            return  PlayAudio(soundAsset,sourceTransform,-1,fixedPitch, false, false, 0f, 0f, -1f);
        } 
        public static int PlayAudio(SoundEventAsset soundAsset, float volume, float pitch, bool loop, Transform sourceTransform = null)
        {
            return  PlayAudio(soundAsset,sourceTransform,volume, pitch, loop, false, 0f, 0f, -1f);
        } 
        
        public static int PlayAudio(SoundEventAsset soundAsset,  Transform sourceTransform, float volume, float pitch, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds)
        {
            int audioID = PrepareSoundAudio(soundAsset,sourceTransform,volume, loop, persist, fadeInSeconds, fadeOutSeconds, currentMusicfadeOutSeconds);
            // if failed return -1
            if (audioID < 0) return audioID;
            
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

            _audioDict[audioID] = soundAsset.GetSource(audioID);;
            
            return audioID;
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

        #region SoundEvents

        public void AddSoundEvents(string soundEventName)
        {
           
        }  
        
        public void AddSoundEvents(string soundEventName, SoundEventAsset asset)
        {
            
        }

        #endregion

        #region GetAudio

        public static SoundSource GetSoundSource(SoundEventAsset soundEventAsset,int audioId)
        {
            return soundEventAsset.GetSource(audioId);
        }
        
        // private static SoundEventAsset GetAudio( bool usePool, int audioID)
        // {
        //     if (_audioDict.ContainsKey(audioID))
        //     {
        //         return _audioDict[audioID];
        //     }
        //
        //     if (usePool && audioPool.ContainsKey(audioID))
        //     {
        //         return audioPool[audioID];
        //     }
        //
        //     return null;
        // }
        //
        
        // private static SoundEventAsset GetAudio(bool usePool, SoundEventAsset soundEventAsset)
        // {
        //     var audioDict = _audioDict;
        //     List<int> audioTypeKeys = new List<int>(audioDict.Keys);
        //     List<int> poolKeys = new List<int>(audioPool.Keys);
        //     List<int> keys = usePool ? audioTypeKeys.Concat(poolKeys).ToList() : audioTypeKeys;
        //     foreach (int key in keys)
        //     {
        //         SoundEventAsset sAsset = null;
        //         if (audioDict.ContainsKey(key))
        //         {
        //             sAsset = audioDict[key];
        //         }
        //         else if(audioPool.ContainsKey(key))
        //         {
        //             sAsset = audioPool[key];
        //         }
        //         if (sAsset == null)
        //         {
        //             return null;
        //         }
        //         
        //         return sAsset;
        //     }
        //
        //     return null;
        // }
        //
        #endregion

        #region Prepare Sound Asset 

      
        private static int PrepareSoundAudio(SoundEventAsset soundEventAsset,Transform sourceTransform, float volume, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds)
        {
            return soundEventAsset.CreateSoundSource(loop, persist, volume, fadeInSeconds, fadeOutSeconds, sourceTransform);
        }

        #endregion

        #region Update

        /// <summary>
        ///  mainly use for destroy audiosource
        /// </summary>
        /// <param name="soundSources"></param>
        private static void UpdateAllAudio(Dictionary<int, SoundSource> soundSources)
        {
            // Go through all audios and update them
            List<int> keys = new List<int>(soundSources.Keys);
            foreach (int key in keys)
            {
                var soundSource = soundSources[key];
                soundSource.Update();
                // Remove it if it is no longer active (playing)
                if (soundSource.NeedRemove  || ( !soundSource.IsPlaying && !soundSource.Paused))
                {
                    Debug.Log($"current assets :{soundSource.belongAsset.currentCount}");
                    soundSource.RemoveInstanceFromAsset();
                    Destroy(soundSource.AudioSource);
                    soundSource.NeedRemove = false;
                    // // Add it to the audio pool in case it needs to be referenced in the future
                    // audioPool.Add(key, sAsset);
                    // sAsset.Pooled = true;
                    _audioDict.Remove(key);
                }
            }
        }

        #endregion
    }
}
