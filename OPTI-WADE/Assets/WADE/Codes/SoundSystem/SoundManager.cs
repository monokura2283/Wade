using System;
using Forrest.Codes.Util.MessageManager;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.SoundSystem
{
    public class SoundManager : MonoBehaviourSingleton<SoundManager>
    {
        private void Start()
        {
            MessageManager.AddListener(SoundEventsCollection.SD_EVENT_TEST, PlayTestSound);
        }



        private void PlayTestSound(IMessage incomingMessage)
        {
            GetComponent<SoundEvent>().Play(0.5f,1f,0.5f,2f);
        }
    }
}
