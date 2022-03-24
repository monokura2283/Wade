using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.SoundSystem;

public class WaterTrigger : MonoBehaviour
{
    [SerializeField] private SoundEventAsset impactWaterSubtleSoundEvent;
    [SerializeField] private SoundEventAsset impactWaterMedianSoundEvent;
    [SerializeField] private SoundEventAsset impactWaterOutSoundEvent;
    
    private float speedSubtleLimit = -0.2f;
    private float speedMedianLimit = -1f;
    private float speedOutLimit = 0.2f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<InteractableItem>() != null)
        {
            var _speedY = other.GetComponent<Rigidbody>().velocity.y;
            //into water
            if(_speedY <= speedSubtleLimit && _speedY > speedMedianLimit)
            {
                SoundManager.PlayAudio(impactWaterSubtleSoundEvent, Mathf.Min(1, (speedSubtleLimit - _speedY)/(speedSubtleLimit - speedMedianLimit)));
            }
            else if (_speedY <= speedMedianLimit)
            {
                SoundManager.PlayAudio(impactWaterMedianSoundEvent, Mathf.Min(1, (speedMedianLimit - _speedY) + 0.5f));
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<InteractableItem>() != null)
        {
            var _speedY = other.GetComponent<Rigidbody>().velocity.y;
            //out of water
            if (_speedY >= speedOutLimit)
            {
                SoundManager.PlayAudio(impactWaterOutSoundEvent, Mathf.Min(1, (_speedY - speedOutLimit) * 0.2f + 0.1f));
            }
        }
    }
}
