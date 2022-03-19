using System.Collections;
using System.Collections.Generic;
using Forrest.Codes.Util.MessageManager;
using UnityEngine;
using WADE.Codes.SoundSystem;

public class TestSoundEvent : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
          MessageManager.SendMessage(SoundEventsCollection.SD_EVENT_TEST);
        }
    }
}
