using UnityEngine;

namespace WADE.Codes.SoundSystem
{
    [CreateAssetMenu(fileName = "SoundEvent", menuName = "ScriptableObjects/SoundAsset", order = 1)]
    public class SoundEventAsset:ScriptableObject
    {
        public string EventName;
        public  AudioClip[] clipArray;
        public RandomPlayType randomPlayType = RandomPlayType.RandomListRoundRobin;
    }
    
    
    public enum RandomPlayType
    {
        RoundRobin,
        RandomListRoundRobin,
        Random,
        NoRepeatRandom,
    }
}