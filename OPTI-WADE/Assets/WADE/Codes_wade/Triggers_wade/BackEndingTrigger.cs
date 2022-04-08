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
    [SerializeField]private CanvasGroup backTitleCanvasGroup;
    [SerializeField]private Image topBlackPanel;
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
            blackPanel.DOFade(1, 10f).SetDelay(3f);
            backTitleCanvasGroup.gameObject.SetActive(true);
            backTitleCanvasGroup.DOFade(1, 9f).SetDelay(4f);
            backTitleCanvasGroup.GetComponent<RectTransform>().DOAnchorPosX(0,5f).SetDelay(4f).SetEase(Ease.OutCubic);
            print("back ending start");
            //back to title
            topBlackPanel.gameObject.SetActive(true);
            topBlackPanel.DOFade(1, 5f).SetDelay(14f).OnComplete(() =>
            {
                Debug.Log("Back to title from back ending!");
            });
        }
        
        

    }
}
