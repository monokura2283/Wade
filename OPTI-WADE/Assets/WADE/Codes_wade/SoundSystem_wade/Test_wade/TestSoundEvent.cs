using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Forrest.Codes.Util.MessageManager;
using UnityEngine;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.SoundSystem_wade;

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
            _audioId =  SoundManager.PlayAudio(asset,transform);  
        }
        if (Input.GetKeyUp(KeyCode.P))
        {
            SoundManager.GetSoundSource(asset, _audioId).AudioSource.DOFade(0, 2f);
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
