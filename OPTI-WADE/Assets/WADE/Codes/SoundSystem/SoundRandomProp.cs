using System;
using UnityEngine;

namespace WADE.Codes.SoundSystem
{
    [Serializable]
    public class SoundRandomProp
    {
        public bool isRandomVolume = false;
        public bool isRandomPitch = false;
        public Vector2 randomVolumeRange = new Vector2(0, 1);
        public Vector2 randomPitchRange = new Vector2(0, 1);
        public RandomPlayType randomPlayType = RandomPlayType.RandomListRoundRobin;

        public SoundRandomProp(bool isRandomPitch, bool isRandomVolume, Vector2 randomPitchRange,
            Vector2 randomVolumeRange)
        {
            this.isRandomPitch = isRandomPitch;
            this.isRandomVolume = isRandomVolume;
            this.randomVolumeRange = randomVolumeRange;
            this.randomPitchRange = randomPitchRange;
        }
    }
}