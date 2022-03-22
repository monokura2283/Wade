using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using WADE.Codes;

public class BgsControl : MonoBehaviour
{

    private float distToOcean = 1f;

    private AudioSource oceanAudioSource;
    private AudioSource underwaterAudioSource;
    private AudioSource heartbeatAudioSource;
    private AudioSource spaceAudioSource;
    // Start is called before the first frame update
    void Start()
    {
        var audioSources = GetComponents<AudioSource>();
        oceanAudioSource = audioSources[0];
        underwaterAudioSource = audioSources[1];
        heartbeatAudioSource = audioSources[2];
        spaceAudioSource = audioSources[3];
    }

    // Update is called once per frame
    void Update()
    {
        distToOcean = WADEGameMain.Instance._wadeCharacterController.GetDistToOcean();

        oceanAudioSource.volume = distToOcean;
        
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
