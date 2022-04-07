using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using WADE.Codes;
using WADE.Codes.Character;
using WADE.Codes_wade.Character_wade;

public class EndingTrigger : MonoBehaviour
{
    [SerializeField]private GameObject endingVCam;
    [SerializeField]private GameObject spaceBg;
    private bool isTriggered = false;
    
    private void OnTriggerEnter(Collider other)
    {
        if (isTriggered)
        {
            return;
        }
        if (other.transform.GetComponent<CharacterMove>() != null)
        {
            isTriggered = true;
            endingVCam.SetActive(true);
            var _mr = spaceBg.GetComponentsInChildren<MeshRenderer>();
            foreach (var child in _mr)
            {
                child.material.DOFloat(1,"_Darken", 3f);
            }
            
        }
    }
}
