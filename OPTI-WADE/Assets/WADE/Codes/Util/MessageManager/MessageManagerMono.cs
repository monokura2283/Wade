using System;
using System.Collections;
using UnityEngine;

namespace Forrest.Codes.Util.MessageManager
{
    public class MessageManagerMono:MonoBehaviour
    {
        void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        public IEnumerator Start()
        {
            WaitForEndOfFrame wof = new WaitForEndOfFrame();
            while (true)
            {
                yield return wof;
                MessageManager.FrameIndex++;
            }
        }
        
        void Update()
        {
            MessageManager.Update();
        }
        public void OnDisable()
        {
            MessageManager.ClearMessages();
            MessageManager.ClearListeners();
        }
    }
}