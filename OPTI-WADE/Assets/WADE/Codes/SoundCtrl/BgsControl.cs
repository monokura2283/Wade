using UnityEngine;
using UnityEngine.Audio;

namespace WADE.Codes.SoundCtrl
{
    public class BgsControl : MonoBehaviour
    {
        public AudioMixer audioMixer;
        
        private AudioSource oceanAudioSource;
        private AudioSource underwaterAudioSource;
        private AudioSource heartbeatAudioSource;
        private AudioSource spaceAudioSource;

        private WADEGameMain _gameMain;
        private bool isLoaded;
        // Start is called before the first frame update
        void Start()
        {
            var audioSources = GetComponents<AudioSource>();
            oceanAudioSource = audioSources[0];
            underwaterAudioSource = audioSources[1];
            heartbeatAudioSource = audioSources[2];
            spaceAudioSource = audioSources[3];
            _gameMain = WADEGameMain.Instance;
            isLoaded = true;
        }

        void Update()
        {
            UpdateCharacterSound();
        }

        
        void UpdateCharacterSound()
        {
            if (isLoaded && _gameMain.isCharacterInitialized)
            {
                var distToOcean =  Mathf.Clamp01((_gameMain.WadeCharacterController.transform.position.y - (-0.2f)) / (1.26f - (-0.2f)));
                oceanAudioSource.volume = distToOcean;
                audioMixer.SetFloat("Walking_Lowpass_CutoffFreq", distToOcean * 19000f + 1000f);
        
                if (distToOcean > 0.4f)
                {
                    heartbeatAudioSource.volume = Mathf.Lerp(heartbeatAudioSource.volume, 0f, 0.8f);
                    underwaterAudioSource.volume = 1 - distToOcean;
                }
                else
                {
                    heartbeatAudioSource.volume = Mathf.Lerp(heartbeatAudioSource.volume, 1f, 0.8f);
                    underwaterAudioSource.volume = Mathf.Lerp(underwaterAudioSource.volume, 1f, 0.8f);
                }
            }
        }
    }
}
