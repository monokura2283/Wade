using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;

public class BackEndingTrigger : MonoBehaviour
{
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
            print("back ending start");
        }
    }
}
