using UnityEngine;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.SoundSystem_wade;

namespace WADE.Codes.SoundCtrl
{
    public class AngerItemShatterredSoundEvent : MonoBehaviour
    {
        [SerializeField]private SoundEventAsset breakSound;
        // Start is called before the first frame update
        void Start()
        {
            SoundManager.PlayAudio(breakSound, transform);
        }

      
    }
}
