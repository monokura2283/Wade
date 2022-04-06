using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using WADE.Codes.Character;
using WADE.Codes_wade.Character_wade;

public class BackEndingTrigger : MonoBehaviour
{
    private bool isTriggered = false;
    [SerializeField]private GameObject backEndingVCam;
    [SerializeField] private GameObject cameraFog;
    [SerializeField]private Image blackPanel;
    private void OnTriggerEnter(Collider other)
    {
        if (isTriggered)
        {
            return;
        }
        if (other.transform.GetComponent<CharacterMove>() != null)
        {
            isTriggered = true;
            backEndingVCam.gameObject.SetActive(true);
            cameraFog.SetActive(true);
            blackPanel.gameObject.SetActive(true);
            blackPanel.DOFade(1, 5f).SetDelay(3f).OnComplete(() =>
            {
                //do sth
            });
            print("back ending start");
        }
    }
}
