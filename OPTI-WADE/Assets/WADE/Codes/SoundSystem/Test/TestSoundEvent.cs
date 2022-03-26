using System.Collections;
using System.Collections.Generic;
using Forrest.Codes.Util.MessageManager;
using UnityEngine;
using WADE.Codes.SoundSystem;

public class TestSoundEvent : MonoBehaviour
{
    /// <summary>
    ///  asset 指定 audio files
    /// </summary>
    public SoundEventAsset asset;

    private int _audioId;
    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.D))
        {
            //直接传入soundAsset， Audio Source 传 null则audio source 为global manager
            SoundManager.PlayAudio(asset,null);
        }
        
        if (Input.GetKeyDown(KeyCode.A))
        {
            //直接传入soundAsset，自定义transform
            _audioId =  SoundManager.PlayAudio(asset,transform);
        }  
        
        if (Input.GetKeyDown(KeyCode.P))
        {
            {
                SoundManager.GetSoundSource(asset, _audioId).Play(1);
            }    
        }
        
        
        if (Input.GetKeyDown(KeyCode.W))
        {
            //直接传入soundAsset，自定义transform
            SoundManager.PlayAudio(asset,0.5f,transform);
        }

       
        
        //从sound bank 播放, 
        if (Input.GetKeyDown(KeyCode.S))
        {
            SoundManager.PlayAudio(SoundEventsCollection.SD_EVENT_TEST);
        }
        
    }
}
