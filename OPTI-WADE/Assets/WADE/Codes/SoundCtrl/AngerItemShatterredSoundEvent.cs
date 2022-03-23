using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.SoundSystem;

public class AngerItemShatterredSoundEvent : MonoBehaviour
{
    [SerializeField]private SoundEventAsset breakSound;
    // Start is called before the first frame update
    void Start()
    {
        SoundManager.PlayAudio(breakSound, transform);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
