using System;
using UnityEngine;
using UnityEngine.Audio;
using WADE.Codes_wade.SoundSystem_wade;

namespace WADE.Codes.SoundSystem
{
    [Serializable]
    public class SoundSource
    {
        [SerializeField] private int audioID;
        [SerializeField]private bool loop;
        [SerializeField]private bool mute;
        [SerializeField]private int priority;
        [SerializeField]private float pitch;
        [SerializeField]private float stereoPan;
        [SerializeField]private float spatialBlend;
        [SerializeField]private float reverbZoneMix;
        [SerializeField] private float dopplerLevel;
        [SerializeField] private float spread;
        [SerializeField] private AudioRolloffMode rolloffMode;
        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private float max3DDistance;
        [SerializeField] private float min3DDistance;
        [SerializeField] private float targetVolume;
        [SerializeField] private float initTargetVolume;
        [SerializeField] private float tempFadeSeconds;
        [SerializeField] private float fadeInterpolater;
        [SerializeField] private float onFadeStartVolume;
        [SerializeField] private Transform sourceTransform;
        [SerializeField] private AudioClip clip;
        [SerializeField] private AudioMixerGroup mixerGroup;
        [SerializeField] public SoundEventAsset belongAsset;
        #region Properties
         public int AudioID { get; private set; }

        /// <summary>
        /// The type of the Audio
        /// </summary>
        public AudioType Type { get; private set; }

        /// <summary>
        /// Whether the audio is currently playing
        /// </summary>
        public bool IsPlaying { get; private set; }

        /// <summary>
        /// Whether the audio is paused
        /// </summary>
        public bool Paused { get; private set; }

        /// <summary>
        /// Whether the audio is stopping
        /// </summary>
        public bool Stopping { get; private set; }

        /// <summary>
        /// Whether the audio is created and updated at least once. 
        /// </summary>
        public bool Activated { get; private set; }

        /// <summary>
        /// Whether the audio is currently pooled. Do not modify this value, it is specifically used by EazySoundManager.
        /// </summary>
        public bool Pooled { get; set; }

        /// <summary>
        /// The volume of the audio. Use SetVolume to change it.
        /// </summary>
        public float Volume { get; set; }

        /// <summary>
        ///  control by pool 
        /// </summary>
        public bool NeedRemove { get;  set; }
        
        /// <summary>
        /// The audio source that is responsible for this audio. Do not modify the audiosource directly as it could result to unpredictable behaviour. Use the Audio class instead.
        /// </summary>
        public AudioSource AudioSource { get; private set; }

        /// <summary>
        /// The source transform of the audio.
        /// </summary>
        public Transform SourceTransform
        {
            get { return sourceTransform; }
            set
            {
                if(value == null)
                {
                    if (SoundManager.Instance != null)
                    {
                        sourceTransform = SoundManager.Instance.gameObject.transform;
                    }
                }
                else
                {
                    sourceTransform = value;
                }
            }
        }
        
        /// <summary>
        /// Audio clip to play/is playing
        /// </summary>
        public AudioClip Clip
        {
            get { return clip; }
            set
            {
                clip = value;
                if (AudioSource != null)
                {
                    AudioSource.clip = clip;
                }
            }
        }

        public AudioMixerGroup MixerGroup
        {
            get { return mixerGroup; }
            set
            {
                mixerGroup = value;
                if (AudioSource != null)
                {
                    AudioSource.outputAudioMixerGroup = mixerGroup;
                }
            }
        }

        /// <summary>
        /// Whether the audio will be lopped
        /// </summary>
        public bool Loop
        {
            get { return loop; }
            set
            {
                loop = value;
                if(AudioSource != null)
                {
                    AudioSource.loop = loop;
                }
            }
        }

        /// <summary>
        /// Whether the audio is muted
        /// </summary>
        public bool Mute
        {
            get { return mute; }
            set
            {
                mute = value;
                if (AudioSource != null)
                {
                    AudioSource.mute = mute;
                }
            }
        }

        /// <summary>
        /// Sets the priority of the audio
        /// </summary>
        public int Priority
        {
            get { return priority; }
            set
            {
                priority = Mathf.Clamp(value, 0, 256);
                if (AudioSource != null)
                {
                    AudioSource.priority = priority;
                }
            }
        }

        /// <summary>
        /// The pitch of the audio
        /// </summary>
        public float Pitch
        {
            get { return pitch; }
            set
            {
                pitch = Mathf.Clamp(value, -3, 3);
                if (AudioSource != null)
                {
                    AudioSource.pitch = pitch;
                }
            }
        }

        /// <summary>
        /// Pans a playing sound in a stereo way (left or right). This only applies to sounds that are Mono or Stereo.
        /// </summary>
        public float StereoPan
        {
            get { return stereoPan; }
            set
            {
                stereoPan = Mathf.Clamp(value, -1, 1);
                if (AudioSource != null)
                {
                    AudioSource.panStereo = stereoPan;
                }
            }
        }

        /// <summary>
        /// Sets how much this AudioSource is affected by 3D spatialisation calculations (attenuation, doppler etc). 0.0 makes the sound full 2D, 1.0 makes it full 3D.
        /// </summary>
        public float SpatialBlend
        {
            get { return spatialBlend; }
            set
            {
                spatialBlend = Mathf.Clamp01(value);
                if (AudioSource != null)
                {
                    AudioSource.spatialBlend = spatialBlend;
                }
            }
        }

        /// <summary>
        /// The amount by which the signal from the AudioSource will be mixed into the global reverb associated with the Reverb Zones.
        /// </summary>
        public float ReverbZoneMix
        {
            get { return reverbZoneMix; }
            set
            {
                reverbZoneMix = Mathf.Clamp(value, 0, 1.1f);
                if (AudioSource != null)
                {
                    AudioSource.reverbZoneMix = reverbZoneMix;
                }
            }
        }

        /// <summary>
        /// The doppler scale of the audio
        /// </summary>
        public float DopplerLevel
        {
            get { return dopplerLevel; }
            set
            {
                dopplerLevel = Mathf.Clamp(value, 0, 5);
                if (AudioSource != null)
                {
                    AudioSource.dopplerLevel = dopplerLevel;
                }
            }
        }

        /// <summary>
        /// The spread angle (in degrees) of a 3d stereo or multichannel sound in speaker space.
        /// </summary>
        public float Spread
        {
            get { return spread; }
            set
            {
                spread = Mathf.Clamp(value, 0, 360);
                if (AudioSource != null)
                {
                    AudioSource.spread = spread;
                }
            }
        }

        /// <summary>
        /// How the audio attenuates over distance
        /// </summary>
        public AudioRolloffMode RolloffMode
        {
            get { return rolloffMode; }
            set
            {
                rolloffMode = value;
                if (AudioSource != null)
                {
                    AudioSource.rolloffMode = rolloffMode;
                }
            }
        }

        /// <summary>
        /// (Logarithmic rolloff) MaxDistance is the distance a sound stops attenuating at.
        /// </summary>
        public float Max3DDistance
        {
            get { return max3DDistance; }
            set
            {
                max3DDistance = Mathf.Max(value, 0.01f);
                if(AudioSource != null)
                {
                    AudioSource.maxDistance = max3DDistance;
                }
            }
        }

        /// <summary>
        /// Within the Min distance the audio will cease to grow louder in volume.
        /// </summary>
        public float Min3DDistance
        {
            get { return min3DDistance; }
            set
            {
                min3DDistance = Mathf.Max(value, 0);
                if (AudioSource != null)
                {
                    AudioSource.minDistance = min3DDistance;
                }
            }
        }

        /// <summary>
        /// Whether the audio persists in between scene changes
        /// </summary>
        public bool Persist { get; set; }

        /// <summary>
        /// How many seconds it needs for the audio to fade in/ reach target volume (if higher than current)
        /// </summary>
        public float FadeInSeconds { get; set; }

        /// <summary>
        /// How many seconds it needs for the audio to fade out/ reach target volume (if lower than current)
        /// </summary>
        public float FadeOutSeconds { get; set; }

        #endregion 
       
        private static int audioCounter = 0;

        public SoundSource(bool loop, bool persist, float volume, float fadeInValue,
            float fadeOutValue, Transform sourceTransform, SoundEventAsset asset)
        {
            //auto increase id
            AudioID = audioCounter;
            audioCounter++;
            this.SourceTransform = sourceTransform;
            this.belongAsset = asset;
            this.Loop = loop;
            this.Persist = persist;
            this.targetVolume = volume;
            this.initTargetVolume = volume;
            this.tempFadeSeconds = -1;
            this.FadeInSeconds = fadeInValue;
            this.FadeOutSeconds = fadeOutValue;
            
            Volume = 0f;
            Pooled = false;
            Mute = false;
            Priority = 128;
            Pitch = 1;
            StereoPan = 0;
            ReverbZoneMix = 1;
            DopplerLevel = 1;
            Spread = 0;
            RolloffMode = AudioRolloffMode.Logarithmic;
            Min3DDistance = 1;
            Max3DDistance = 500;
            IsPlaying = false;
            Paused = false;
            Activated = false;
            NeedRemove = false;
        }

        #region Play Function

        public void Play()
        {
            Play(initTargetVolume);
        }
        
        public void Play(float volume)
        {
            if (AudioSource == null)
            {
                CreateAudioSource();
            }

            AudioSource.Play();
            IsPlaying = true;
            fadeInterpolater = 0f;
            onFadeStartVolume = Volume;
            targetVolume = volume;
        }
        



        #endregion
   
        /// <summary>
        ///  audio source component
        /// </summary>
        public void CreateAudioSource()
        {
            AudioSource = SourceTransform.gameObject.AddComponent<AudioSource>() as AudioSource;
            AudioSource.clip = Clip;
            AudioSource.loop = Loop;
            AudioSource.mute = Mute;
            AudioSource.volume = Volume;
            AudioSource.priority = Priority;
            AudioSource.pitch = Pitch;
            AudioSource.panStereo = StereoPan;
            AudioSource.spatialBlend = SpatialBlend;
            AudioSource.reverbZoneMix = ReverbZoneMix;
            AudioSource.dopplerLevel = DopplerLevel;
            AudioSource.spread = Spread;
            AudioSource.rolloffMode = RolloffMode;
            AudioSource.maxDistance = Max3DDistance;
            AudioSource.minDistance = Min3DDistance;
            AudioSource.outputAudioMixerGroup = MixerGroup;
        }

        
          public void Update()
        {
            if (AudioSource == null)
            {
                return;
            }

            Activated = true;

            // // Increase/decrease volume to reach the current target
            // if (Volume != targetVolume)
            // {
            //     float fadeValue;
            //     fadeInterpolater += Time.unscaledDeltaTime;
            //     if (Volume > targetVolume)
            //     {
            //         fadeValue = tempFadeSeconds != -1 ? tempFadeSeconds : FadeOutSeconds;
            //     }
            //     else
            //     {
            //         fadeValue = tempFadeSeconds != -1 ? tempFadeSeconds : FadeInSeconds;
            //     }
            //
            //     Volume = Mathf.Lerp(onFadeStartVolume, targetVolume, fadeInterpolater / fadeValue);
            // }
            // else if (tempFadeSeconds != -1)
            // {
            //     tempFadeSeconds = -1;
            // }

            // todo volume set
          

            // Completely stop audio if it finished the process of stopping
            if (Volume == 0f && Stopping)
            {
                AudioSource.Stop();
                Stopping = false;
                IsPlaying = false;
                Paused = false;
            }

            // Update playing status
            if (AudioSource.isPlaying != IsPlaying && Application.isFocused)
            {
                IsPlaying = AudioSource.isPlaying;
            }
        }

          /// <summary>
          ///  remove instance from asset
          /// </summary>
          public void RemoveInstanceFromAsset()
          {
              if (belongAsset != null)
              {
                  Debug.Log( belongAsset._soundSources.Count);
                  belongAsset._soundSources.Remove(AudioID);
              }
          }
    }
}