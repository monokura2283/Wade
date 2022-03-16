using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SoundEvent : MonoBehaviour
{
    [SerializeField] private AudioClip[] clipArray;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private RandomPlayType randomPlayType = RandomPlayType.RandomListRoundRobin;
    private int clipIndex= 0;
    private int previousClipIndex = -2;
    
    public enum RandomPlayType
    {
        RoundRobin,
        RandomListRoundRobin,
        Random,
        NoRepeatRandom,
    }


    
    public void Play(float volumeMin = 1f, float volumeMax= 1f, float pitchMin= 1f, float pitchMax= 1f)
    {
        if (clipArray.Length == 0)
        {
            Debug.Log("WARNING: clipArray is empty");
            return;
        }

        if (audioSource == null)
        {
            Debug.Log("WARNING: audioSource is null");
            return;
        }
        
        //random volume and pitch
        audioSource.volume = Random.Range(volumeMin, volumeMax);
        audioSource.pitch = Random.Range(pitchMin, pitchMax);
        
        //play sound
        //if length == 1, no need to randomize
        if (clipArray.Length == 1) 
        {
            audioSource.PlayOneShot(clipArray[0]);
            return;
        }
        
        //if length > 1, randomize by RandomPlayType
        switch (randomPlayType)
        {
            case RandomPlayType.RoundRobin:
                if (clipIndex < clipArray.Length)
                {
                    audioSource.PlayOneShot(clipArray[clipIndex]);
                    clipIndex++;
                }
                else
                {
                    clipIndex = 0;
                    audioSource.PlayOneShot(clipArray[clipIndex]);
                    clipIndex++;
                }
                break;
            
            case RandomPlayType.RandomListRoundRobin:
                if (previousClipIndex == -1)//when first-time triggered, shuffle it.
                {
                    ShuffleClipArray();
                    previousClipIndex = 0;
                }
                if (clipIndex < clipArray.Length)
                {
                    audioSource.PlayOneShot(clipArray[clipIndex]);
                    clipIndex++;
                }
                else
                {
                    clipIndex = 0;
                    ShuffleClipArray();
                    audioSource.PlayOneShot(clipArray[clipIndex]);
                    clipIndex++;
                }
                break;
            
            case RandomPlayType.Random:
                clipIndex = Random.Range(0, clipArray.Length);
                audioSource.PlayOneShot(clipArray[clipIndex]);
                break;
            
            case RandomPlayType.NoRepeatRandom:
                clipIndex = Random.Range(0, clipArray.Length);
                if (clipIndex == previousClipIndex)
                {
                    clipIndex = (clipIndex + 1) % clipArray.Length;
                }
                audioSource.PlayOneShot(clipArray[clipIndex]);
                break;
            
            default:
                Debug.Log("WARNING: No such a RandomPlayType!");
                break;
        }
    }
    
    private void ShuffleClipArray() 
    {
        for (int i = 0; i < clipArray.Length - 1; i++) 
        {
            int rnd = Random.Range(i, clipArray.Length);
            var tempClip = clipArray[rnd];
            clipArray[rnd] = clipArray[i];
            clipArray[i] = tempClip;
        }
    }


}
