using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using WADE.Codes;
using WADE.Codes.Character;

public class EndingTrigger : MonoBehaviour
{
    [SerializeField]private GameObject endingVCam;
    [SerializeField]private GameObject spaceBg;
    private bool isTriggered = false;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.GetComponent<CharacterMove>() != null)
        {
            isTriggered = true;
            endingVCam.SetActive(true);
            Color tint = new Color(0,0,0,1);
            spaceBg.GetComponent<MeshRenderer>().material.DOVector(tint,"_Tint", 2f);
        }
    }
}
