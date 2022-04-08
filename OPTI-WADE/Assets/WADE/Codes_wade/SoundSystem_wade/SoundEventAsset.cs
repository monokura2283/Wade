using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace WADE.Codes.SoundSystem
{
    [CreateAssetMenu(fileName = "SoundEvent", menuName = "WADE/SoundAsset", order = 1)]
    public class SoundEventAsset:ScriptableObject
    {
        public static int soundID;
        public string fileName;
        public  List<AudioClip> clipList;
        public AudioMixerGroup mixerGroup;
        
        [Header("模板设定")]
        [SerializeField] private bool isRandomVolume = false;
        [SerializeField] private bool isRandomPitch = false;
        [SerializeField] private Vector2 randomVolumeRange = new Vector2(0.5f, 1);
        [SerializeField] private Vector2 randomPitchRange = new Vector2(0.5f, 1);
        [SerializeField] public RandomPlayType randomPlayType = RandomPlayType.RandomListRoundRobin;
        [SerializeField] public InsertWay limitInsertWay = InsertWay.NoLimit;
        [SerializeField] private float maxInstancesCount = 5;
        public int currentCount => _soundSources.Count;
        
        [Header("参数")]        
        public SoundRandomProp soundRandomProp = null;
        
        private int currentPlayIndex;
        private int prevPlayIndex = -1; // initial magic number
        private bool isRandomPropInitialized = false;
        [Header("自动初始值")]
        public SoundSource _soundSource;
        // cache
        private Dictionary<int, SoundSource> _soundSources = new Dictionary<int, SoundSource>();
        
        #region API

        #region play

          public void Play()
        {
            Play(null);
        }

        public void Play(Transform sourceTransform)
        {
            Play(sourceTransform,-1, -1);
        }

        public void Play(float fixedValue,SoundParaType paraType = SoundParaType.Volume)
        {
            switch (paraType)
            {
                case SoundParaType.Volume:
                    Play(null,fixedValue, -1);
                    break; 
                case SoundParaType.Pitch:
                    Play(null,-1, fixedValue);
                    break;
            }
        }

        public void Play(float fixedVolume, float fixedPitch)
        {
            Play(null,fixedVolume, fixedPitch);
        }
        /// <summary>
        ///  final update settings before play the audio
        /// </summary>
        /// <param name="sourceTransform"></param>
        /// <param name="fixedVolume"></param>
        /// <param name="soundRandomProp"></param>
        public void Play(Transform sourceTransform, float fixedVolume, float fixedPitch)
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

            var randomProp = GetRandomProp();
            
            if(randomProp != null)
            {
                if (fixedVolume < 0 && isRandomVolume)
                {
                    //random volume and pitch
                    _soundSource.Volume = (float)Random.Range(randomProp.randomVolumeRange.x, randomProp.randomVolumeRange.y);
                }
                
                if (fixedPitch < 0 && isRandomPitch)
                {
                    _soundSource.Pitch = (float) Random.Range(randomProp.randomPitchRange.x,randomProp.randomPitchRange.y );
                }
            }
            
            if(fixedVolume > 0)
            {
                _soundSource.Volume = fixedVolume;
            }

            if (fixedPitch > 0)
            {
                _soundSource.Pitch = fixedPitch;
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

        #region Create

        public int CreateSoundSource(bool loop, bool persist, float volume, float fadeInValue,
            float fadeOutValue, Transform sourceTransform)
        {
            if ( currentCount >= maxInstancesCount)
            {
                var keys = _soundSources.Keys.ToList();
                switch (limitInsertWay)
                {
                    case InsertWay.NoReplace:
                        return -1; // invalid id
                    case InsertWay.ReplaceQueueHead:
                        keys.Sort();
                        var head = keys.First();
                        if (_soundSources.ContainsKey(head))
                        {
                            _soundSources[head].NeedRemove = true;
                            _soundSources.Remove(head);
                        }
                        break;
                    case InsertWay.ReplaceQueueTail:
                        keys.Sort();
                        var tail = keys.Last();
                        if (_soundSources.ContainsKey(tail))
                        {
                            _soundSources[tail].NeedRemove = true;
                            _soundSources.Remove(tail);
                        }
                        _soundSources.Remove(keys.Last());
                        break;
                }
            }
            
            // add new audio into queue
            _soundSource = new SoundSource(loop, persist, volume, fadeInValue, fadeOutValue, sourceTransform);
            _soundSources[_soundSource.AudioID] = _soundSource;
            return _soundSource.AudioID;
        }
        

        #endregion

        #region Get

        public SoundSource GetSource(int audioID)
        {
            if (_soundSources.ContainsKey(audioID))
            {
                return _soundSources[audioID];
            }

            return null;
        }

        #endregion
        #endregion

        #region Helper

        
        private void PrepSoundSource()
        {
            if (clipList == null || clipList.Count <= 0)
            {
                return;
            }
        }

        private SoundRandomProp GetRandomProp()
        {
            if (!isRandomPropInitialized)
            {
                soundRandomProp = new SoundRandomProp(isRandomPitch, isRandomVolume, randomPitchRange, randomVolumeRange);
                isRandomPropInitialized = true;
            }
            return soundRandomProp;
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
    
    /// <summary>
    ///  插入新音频的替换方式
    /// 1. 无限制
    /// 2. 不替换
    /// 3. 删除最早音频，插入队尾
    /// 4. 删除最新音频，插入队尾
    /// </summary>
    public enum InsertWay
    {
        NoLimit, 
        NoReplace,
        ReplaceQueueHead,
        ReplaceQueueTail,
    }

    
}