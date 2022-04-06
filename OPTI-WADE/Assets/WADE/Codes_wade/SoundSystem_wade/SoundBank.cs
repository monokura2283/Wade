using System;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.SoundSystem;

namespace WADE.Codes_wade.SoundSystem_wade
{
    public class SoundBank
    {
        private string folder = String.Empty;
        private Dictionary<string, SoundEventAsset> _dictionary = null;
        public bool isValid = false;
        public SoundBank(string folder)
        {
         
        }

        public SoundEventAsset GetSoundEventAsset(string fileName)
        {
            if (_dictionary.ContainsKey(fileName.ToLower()))
            {
                return _dictionary[fileName];
            }
            else
            {
                Debug.LogError($"{fileName} is null! Please check the event name.");
                return null;
            }   
        }
    }
}