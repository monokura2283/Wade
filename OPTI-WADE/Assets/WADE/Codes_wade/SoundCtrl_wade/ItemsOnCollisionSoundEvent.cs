using MoreMountains.NiceVibrations;
using UnityEngine;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.SoundSystem_wade;

namespace WADE.Codes.SoundCtrl
{
    public class ItemsOnCollisionSoundEvent : MonoBehaviour
    {
        public int soundPriority = 0;
        [SerializeField]private SoundEventAsset onCollisionSound;
        public float speedLimit = 1f;
        private void OnCollisionEnter(Collision other)
        {
        
            if (other.gameObject.layer == 29)//hit the invisible floor
            {
                return;
            }

            var _otherItemsOnCollisionSoundEvent = other.gameObject.GetComponent<ItemsOnCollisionSoundEvent>();
            if (_otherItemsOnCollisionSoundEvent!= null)
            {
                if(_otherItemsOnCollisionSoundEvent.soundPriority > soundPriority) //do not play collision sound if it has a low priority
                {
                    return;
                }
                else if (_otherItemsOnCollisionSoundEvent.soundPriority == soundPriority && other.gameObject.GetInstanceID() > GetInstanceID())//if same priority (same type of sound), only play one of it
                {
                    return;
                }
            }
        
        
            if (other.relativeVelocity.magnitude > speedLimit)
            {
                var soundVolume = Mathf.Min((other.relativeVelocity.magnitude - speedLimit) * 1f + 0.2f, 1f);
                
                SoundManager.PlayAudio(onCollisionSound,soundVolume, transform);
                
                //VIB
                MMVibrationManager.Haptic(HapticTypes.LightImpact);
            }
        }
    }
}
