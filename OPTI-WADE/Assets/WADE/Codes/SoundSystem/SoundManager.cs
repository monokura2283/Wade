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
        [SerializeField] private List<WADE.Codes.SoundSystem.SoundEventAsset> _list = new List<WADE.Codes.SoundSystem.SoundEventAsset>();
        private Dictionary<string, SoundEventAsset> _dictionary;
        
        
        
        
        private void Start()
        {
            _dictionary = _list.ToDictionary(asset => asset.fileName, asset => asset);
        }



        public static void PlayAudio(string soundEvent,float volume, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds, Transform sourceTransform)
        {
                
        }
        
        
        private static void PlayAudio(SoundEventAsset soundAsset, float volume, bool loop, bool persist, float fadeInSeconds, float fadeOutSeconds, float currentMusicfadeOutSeconds, Transform sourceTransform)
        {
      //     soundAsset.Play(sourceTransform);
        }
        

        public void AddSoundEvents(string soundEventName)
        {
            if (_dictionary.ContainsKey(soundEventName))
            {
              //  MessageManager.AddListener(soundEventName,AddSoundEvents(soundEventName,_dictionary[soundEventName]));
            }
        }  
        
        public void AddSoundEvents(string soundEventName, SoundEventAsset asset)
        {
            
         //  MessageManager.AddListener(soundEventName,);
        }
        
        

        void PlaySoundEventAsset( SoundEventAsset asset, float volumeMin = 1f, float volumeMax= 1f, float pitchMin= 1f, float pitchMax= 1f)
        {
            
        }
      
    }
}
