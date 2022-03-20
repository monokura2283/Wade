using System.Collections;
using System.Collections.Generic;
using Forrest.Codes.Util.MessageManager;
using UnityEngine;
using WADE.Codes.SoundSystem;

public class TestSoundEvent : MonoBehaviour
{
    public SoundEventAsset asset;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
          MessageManager.SendMessage(SoundEventsCollection.SD_EVENT_TEST);
        }
        
        if (Input.GetKeyDown(KeyCode.D))
        {
            SoundManager.PlayAudio(asset,null);
        }
    }
}
