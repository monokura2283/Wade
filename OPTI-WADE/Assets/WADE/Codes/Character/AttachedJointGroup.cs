using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class AttachedJointGroup : MonoBehaviour
{
    public Ragd_PostAttach jointPinLeftLeg;
    public Ragd_PostAttach jointPinRightLeg;
    public Ragd_PostAttach jointPinNeck;

    private FishingNetCtrl fishingNetCtrl;
    
    // Start is called before the first frame update
    void Start()
    {
        fishingNetCtrl = GameObject.Find("D_Fishnet").GetComponent<FishingNetCtrl>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            DoJointPinAnimation_MoveForwardFailed();
        }
        if (Input.GetKeyDown(KeyCode.N))
        {
            DoJointPinAnimation_MoveBackwardFailed();
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            DoJointPinAnimation_MoveForwardTrapped();
        }
        if (Input.GetKeyDown(KeyCode.K))
        {
            DoJointPinAnimation_MoveBackwardTrapped();
        }
    }

    public void DoJointPinAnimation_MoveForwardFailed()
    {
        Sequence sequence_RightLeg = DOTween.Sequence();
        sequence_RightLeg.Append(DOTween.To(() => jointPinRightLeg.targetPos, x => jointPinRightLeg.targetPos = x, jointPinRightLeg.oriPos + new Vector3(0,0.3f,0.1f), 0.5f).SetEase(Ease.OutQuad));
        sequence_RightLeg.Append(DOTween.To(() => jointPinRightLeg.targetPos, x => jointPinRightLeg.targetPos = x, jointPinRightLeg.oriPos, 0.5f).SetEase(Ease.InOutQuad));
        sequence_RightLeg.OnComplete(() => { jointPinRightLeg.targetPos = jointPinRightLeg.oriPos; });
        sequence_RightLeg.Play();
        
        Sequence sequence_LeftLeg = DOTween.Sequence();
        sequence_LeftLeg.Append(DOTween.To(() => jointPinLeftLeg.targetPos, x => jointPinLeftLeg.targetPos = x, jointPinLeftLeg.oriPos + new Vector3(0,0,-0.05f), 0.5f).SetEase(Ease.OutQuad));
        sequence_LeftLeg.Append(DOTween.To(() => jointPinLeftLeg.targetPos, x => jointPinLeftLeg.targetPos = x, jointPinLeftLeg.oriPos, 0.5f).SetEase(Ease.InOutQuad));
        sequence_LeftLeg.OnComplete(() => { jointPinLeftLeg.targetPos = jointPinLeftLeg.oriPos; });
        sequence_LeftLeg.Play();

        Sequence sequence_jointPinNeck = DOTween.Sequence();
        sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos + new Vector3(0,0,0.2f), 0.5f).SetEase(Ease.OutQuad));
        sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos, 0.5f).SetEase(Ease.InOutQuad));
        sequence_jointPinNeck.OnComplete(() => { jointPinNeck.targetPos = jointPinNeck.oriPos; });
        sequence_jointPinNeck.Play();

    }

    public void DoJointPinAnimation_MoveBackwardFailed()
    {

        Sequence sequence_RightLeg = DOTween.Sequence();
        sequence_RightLeg.Append(DOTween.To(() => jointPinRightLeg.targetPos, x => jointPinRightLeg.targetPos = x, jointPinRightLeg.oriPos + new Vector3(0,0.3f,-0.2f), 0.5f).SetEase(Ease.OutQuad));
        sequence_RightLeg.Append(DOTween.To(() => jointPinRightLeg.targetPos, x => jointPinRightLeg.targetPos = x, jointPinRightLeg.oriPos, 0.5f).SetEase(Ease.InOutQuad));
        sequence_RightLeg.OnComplete(() => { jointPinRightLeg.targetPos = jointPinRightLeg.oriPos; });
        sequence_RightLeg.Play();
        
        Sequence sequence_jointPinNeck = DOTween.Sequence();
        sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos + new Vector3(0,0,-0.2f), 0.5f).SetEase(Ease.OutQuad));
        sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos, 0.5f).SetEase(Ease.InOutQuad));
        sequence_jointPinNeck.OnComplete(() => { jointPinNeck.targetPos = jointPinNeck.oriPos; });
        sequence_jointPinNeck.Play();
    }

    public void DoJointPinAnimation_MoveForwardTrapped()
    {
        Sequence sequence_jointPinNeck = DOTween.Sequence();
        sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos + new Vector3(0,0,0.5f), 0.5f).SetEase(Ease.OutQuad));
        sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos, 0.5f).SetEase(Ease.InOutQuad));
        sequence_jointPinNeck.OnComplete(() => { jointPinNeck.targetPos = jointPinNeck.oriPos; });
        sequence_jointPinNeck.Play();
        
        Sequence sequence_fishingNet = DOTween.Sequence();
        sequence_fishingNet.Append(DOTween.To(() => fishingNetCtrl.offsetX, x => fishingNetCtrl.offsetX = x, -0.2f, 0.5f).SetEase(Ease.OutQuad));
        sequence_fishingNet.Append(DOTween.To(() => fishingNetCtrl.offsetX, x => fishingNetCtrl.offsetX = x, 0, 0.5f).SetEase(Ease.InOutQuad));
        sequence_fishingNet.OnComplete(() => { fishingNetCtrl.offsetX = 0; });
        sequence_fishingNet.Play();
    }
    
    public void DoJointPinAnimation_MoveBackwardTrapped()
    {
        Sequence sequence_jointPinNeck = DOTween.Sequence();
        sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos + new Vector3(0,0,-0.5f), 0.5f).SetEase(Ease.OutQuad));
        sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos, 0.5f).SetEase(Ease.InOutQuad));
        sequence_jointPinNeck.OnComplete(() => { jointPinNeck.targetPos = jointPinNeck.oriPos; });
        sequence_jointPinNeck.Play();
        
        Sequence sequence_fishingNet = DOTween.Sequence();
        sequence_fishingNet.Append(DOTween.To(() => fishingNetCtrl.offsetX, x => fishingNetCtrl.offsetX = x, 0.2f, 0.5f).SetEase(Ease.OutQuad));
        sequence_fishingNet.Append(DOTween.To(() => fishingNetCtrl.offsetX, x => fishingNetCtrl.offsetX = x, 0, 0.5f).SetEase(Ease.InOutQuad));
        sequence_fishingNet.OnComplete(() => { fishingNetCtrl.offsetX = 0; });
        sequence_fishingNet.Play();
    }
}
