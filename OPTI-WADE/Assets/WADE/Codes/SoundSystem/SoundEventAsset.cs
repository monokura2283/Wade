using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace WADE.Codes.SoundSystem
{
    [CreateAssetMenu(fileName = "SoundEvent", menuName = "ScriptableObjects/SoundAsset", order = 1)]
    public class SoundEventAsset:ScriptableObject
    {
        public string fileName;
        public  List<AudioClip> clipList;
        public AudioMixerGroup mixerGroup;
        
        [Header("随机设定")]
        public bool isRandomVolume = false;
        public bool isRandomPitch = false;
        public Vector2 randomVolumeRange = new Vector2(0, 1);
        public Vector2 randomPitchRange = new Vector2(0, 1);
        public RandomPlayType randomPlayType = RandomPlayType.RandomListRoundRobin;
        
        private int currentPlayIndex;
        private int prevPlayIndex = -1; // initial magic number
       
        [Header("自动初始值")]
        public SoundSource _soundSource;

        #region API

        public void Play()
        {
            Play(null);
        }

        public void Play(Transform sourceTransform)
        {
            Play(sourceTransform,randomVolumeRange,randomPitchRange);
        }

        public void Play(float volume)
        {
           Play(null,randomVolumeRange,randomPitchRange);
        }
        
        public void Play(Transform sourceTransform, 
             Vector2 randVolumeRange, Vector2 randPitchRange)
        {
            if (clipList.Count == 0)
            {
                Debug.Log("WARNING: clipArray is empty");
                return;
            }
            
            if (_soundSource == null)
            {
                Debug.Log("WARNING: audioSource is null");
                return;
            }

            if (isRandomVolume)
            {
                //random volume and pitch
                _soundSource.Volume = (float)Random.Range(randVolumeRange.x, randVolumeRange.y);
            }

            if (isRandomPitch)
            {
                _soundSource.Pitch = (float) Random.Range(randPitchRange.x,randPitchRange.y );
            }
         
            
            //play sound
            //if length == 1, no need to randomize
            if (clipList.Count == 1)
            {
                _soundSource.Clip = clipList[0];
            }
            else
            {
                //if length > 1, randomize by RandomPlayType
                switch (randomPlayType)
                {
                    case RandomPlayType.RoundRobin:
                        currentPlayIndex = currentPlayIndex >= clipList.Count ? 0 : currentPlayIndex; 
                        _soundSource.Clip = clipList[currentPlayIndex];
                        currentPlayIndex++;
                        break;
                    case RandomPlayType.RandomListRoundRobin:
                        //shuffule
                        if (prevPlayIndex == -1 || currentPlayIndex >= clipList.Count) //when first-time triggered, shuffle it.
                        {
                            ShuffleClipArray();
                        }
                        currentPlayIndex = currentPlayIndex >= clipList.Count ? 0 : currentPlayIndex; 
                        _soundSource.Clip = clipList[currentPlayIndex];
                        prevPlayIndex = currentPlayIndex;
                        currentPlayIndex++;
                        break;
                    case RandomPlayType.Random:
                        currentPlayIndex = Random.Range(0, clipList.Count);
                        _soundSource.Clip = clipList[currentPlayIndex];
                        break;
                    case RandomPlayType.NoRepeatRandom:
                        currentPlayIndex = Random.Range(0, clipList.Count);
                        if (currentPlayIndex == prevPlayIndex)
                        {
                            currentPlayIndex = (currentPlayIndex + 1) % clipList.Count;
                        }
                        _soundSource.Clip = clipList[currentPlayIndex];
                        prevPlayIndex = currentPlayIndex;
                        break;
                }
            }

            _soundSource.MixerGroup = mixerGroup;         
            _soundSource.Play();
        }
  
        #endregion

        #region Helper

        private void PrepSoundSource()
        {
            if (clipList == null || clipList.Count <= 0)
            {
                return;
            }
        }

        private void ShuffleClipArray() 
        {
            for (int i = 0; i < clipList.Count - 1; i++) 
            {
                int rnd = Random.Range(i, clipList.Count);
                (clipList[rnd], clipList[i]) = (clipList[i], clipList[rnd]);
            }
        }
        #endregion
          
 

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