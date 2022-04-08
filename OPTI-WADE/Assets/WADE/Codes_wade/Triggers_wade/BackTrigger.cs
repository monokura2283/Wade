using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes_wade.Character_wade;

public class BackTrigger : MonoBehaviour
{
    private bool isTriggered = false;

    public Animator HandsAndStairAnimation;
    public GameObject handGroup;
    public GameObject handWavesLeft;
    public GameObject handWavesRight;
    public GameObject depression;
    public GameObject upperTrigger2;

    public GameObject lowerTrigger2;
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
        if (isTriggered)
        {
            return;
        }
        if (other.transform.GetComponent<CharacterMove>() != null)
        {
            //todo: enable turn around;
            //change hand model and enable triggers
            HandsAndStairAnimation.Play("IDLE",0,0);
            upperTrigger2.SetActive(true);
            lowerTrigger2.SetActive(true);
            
            handGroup.SetActive(false);
            handWavesRight.SetActive(false);
            handWavesLeft.SetActive(false);
            
            depression.SetActive(false);

            WADECharacterController.Instance.CanManualTurn = true;
            print("can go back now");
            
        }
    }
}
