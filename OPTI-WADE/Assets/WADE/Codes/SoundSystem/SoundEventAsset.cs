using System;
using System.IO;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace WADE.Codes.SoundSystem
{
    [CreateAssetMenu(fileName = "SoundEvent", menuName = "ScriptableObjects/SoundAsset", order = 1)]
    public class SoundEventAsset:ScriptableObject
    {
        public string fileName;
        public  AudioClip[] clipArray;
        public RandomPlayType randomPlayType = RandomPlayType.RandomListRoundRobin;
        public SoundSource _soundSource;
     



        #region API
    //     public void Play(Transform sourceTransform = null, float volumeMin = 1f, float volumeMax= 1f, float pitchMin= 1f, float pitchMax= 1f)
    // {
    //     if (clipArray.Length == 0)
    //     {
    //         Debug.Log("WARNING: clipArray is empty");
    //         return;
    //     }
    //
    //     if (_audioSource == null)
    //     {
    //         Debug.Log("WARNING: audioSource is null");
    //     }
    //     
    //     //random volume and pitch
    //     audioSource.volume = Random.Range(volumeMin, volumeMax);
    //     audioSource.pitch = Random.Range(pitchMin, pitchMax);
    //     
    //     //play sound
    //     //if length == 1, no need to randomize
    //     if (clipArray.Length == 1) 
    //     {
    //         audioSource.PlayOneShot(clipArray[0]);
    //         return;
    //     }
    //     
    //     //if length > 1, randomize by RandomPlayType
    //     switch (randomPlayType)
    //     {
    //         case RandomPlayType.RoundRobin:
    //             if (clipIndex < clipArray.Length)
    //             {
    //                 audioSource.PlayOneShot(clipArray[clipIndex]);
    //                 clipIndex++;
    //             }
    //             else
    //             {
    //                 clipIndex = 0;
    //                 audioSource.PlayOneShot(clipArray[clipIndex]);
    //                 clipIndex++;
    //             }
    //             break;
    //         
    //         case RandomPlayType.RandomListRoundRobin:
    //             if (previousClipIndex == -1)//when first-time triggered, shuffle it.
    //             {
    //                 ShuffleClipArray();
    //                 previousClipIndex = 0;
    //             }
    //             if (clipIndex < clipArray.Length)
    //             {
    //                 audioSource.PlayOneShot(clipArray[clipIndex]);
    //                 clipIndex++;
    //             }
    //             else
    //             {
    //                 clipIndex = 0;
    //                 ShuffleClipArray();
    //                 audioSource.PlayOneShot(clipArray[clipIndex]);
    //                 clipIndex++;
    //             }
    //             break;
    //         
    //         case RandomPlayType.Random:
    //             clipIndex = Random.Range(0, clipArray.Length);
    //             audioSource.PlayOneShot(clipArray[clipIndex]);
    //             break;
    //         
    //         case RandomPlayType.NoRepeatRandom:
    //             clipIndex = Random.Range(0, clipArray.Length);
    //             if (clipIndex == previousClipIndex)
    //             {
    //                 clipIndex = (clipIndex + 1) % clipArray.Length;
    //             }
    //             audioSource.PlayOneShot(clipArray[clipIndex]);
    //             break;
    //         
    //         default:
    //             Debug.Log("WARNING: No such a RandomPlayType!");
    //             break;
    //     }
    // }
        #endregion



        #region Helper
        // private void CreateAudioSource()
        // {
        //     _audioSource = SourceTransform.gameObject.AddComponent<AudioSource>() as AudioSource;
        //     _audioSource.clip = Clip;
        //     _audioSource.loop = Loop;
        //     _audioSource.mute = Mute;
        //     _audioSource.volume = Volume;
        //     _audioSource.priority = Priority;
        //     _audioSource.pitch = Pitch;
        //     _audioSource.panStereo = StereoPan;
        //     _audioSource.spatialBlend = SpatialBlend;
        //     _audioSource.reverbZoneMix = ReverbZoneMix;
        //     _audioSource.dopplerLevel = DopplerLevel;
        //     _audioSource.spread = Spread;
        //     _audioSource.rolloffMode = RolloffMode;
        //     _audioSource.maxDistance = Max3DDistance;
        //     _audioSource.minDistance = Min3DDistance;
        // }
        //

        #endregion
          
          private void ShuffleClipArray() 
          {
              for (int i = 0; i < clipArray.Length - 1; i++) 
              {
                  int rnd = Random.Range(i, clipArray.Length);
                  (clipArray[rnd], clipArray[i]) = (clipArray[i], clipArray[rnd]);
              }
          }

          #region Mono
          private void OnValidate()
          {
              fileName = name;
          }
          #endregion          
      

    }
    
    
    public enum RandomPlayType
    {
        RoundRobin,
        RandomListRoundRobin,
        Random,
        NoRepeatRandom,
    }
    
    
}