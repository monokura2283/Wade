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
        
        
        
        

        public int sampleDataLength = 1024;
        public float loudnessMultiply = 10f;
        
        private float currentUpdateTime = 0f;
 
        private float clipLoudness;
        private float clipLoudness_lastframe;
        private float[] clipSampleData;
        
        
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
            
            clipSampleData = new float[sampleDataLength];
        }

        void Update()
        {
            UpdateCharacterSound();
            //print(GetHeartBeatLoudness());
        }

        
        void UpdateCharacterSound()
        {
            var distToOcean =  Mathf.Clamp01((_gameMain.WadeCharacterController.transform.position.y - (-0.2f)) / (1.26f - (-0.2f)));
            oceanAudioSource.volume = distToOcean;
            audioMixer.SetFloat("Walking_Lowpass_CutoffFreq", distToOcean * 10000f);
            audioMixer.SetFloat("ItemSfx_Lowpass_CutoffFreq", Mathf.Lerp(10000f,1000f, 1-distToOcean));
            audioMixer.SetFloat("ItemSfx_Lowpass_Resonance", Mathf.Lerp(1,1.5f, 1-distToOcean));
        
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


        private float attenuation = 0.95f;
        public float GetHeartBeatLoudness()
        {
            clipLoudness_lastframe = clipLoudness;
            currentUpdateTime = 0f;
            heartbeatAudioSource.clip.GetData(clipSampleData,
                heartbeatAudioSource
                    .timeSamples); //I read 1024 samples, which is about 80 ms on a 44khz stereo clip, beginning at the current sample position of the clip.
            clipLoudness = 0f;
            foreach (var sample in clipSampleData)
            {
                clipLoudness += Mathf.Abs(sample);
            }

            clipLoudness /= sampleDataLength; //clipLoudness is what you are looking for

            if (clipLoudness < clipLoudness_lastframe)
            {
                clipLoudness = Mathf.Max(clipLoudness, clipLoudness_lastframe * attenuation);
            }
            
            return clipLoudness * loudnessMultiply;
        }
    }
}
