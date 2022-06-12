using DG.Tweening;
using UnityEngine;
using WADE.Codes.CameraMrg;
using WADE.Codes_wade.ItemsCtrl_wade;

namespace WADE.Codes.Character
{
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
        
        public void DoJointPinAnimationMoveForwardFailed()
        {
         DOTween.Sequence().Append(DOTween.
                 To(() => jointPinRightLeg.targetPos, x => jointPinRightLeg.targetPos = x, jointPinRightLeg.oriPos + new Vector3(0,0.1f,0.2f), 0.5f).SetEase(Ease.OutQuad))
             //.Append(DOTween.To(() => jointPinRightLeg.targetPos, x => jointPinRightLeg.targetPos = x, jointPinRightLeg.oriPos, 0.5f).SetEase(Ease.InOutQuad))
             //.OnComplete(() => { jointPinRightLeg.targetPos = jointPinRightLeg.oriPos; })
             .Play();
        
            Sequence sequence_LeftLeg = DOTween.Sequence();
            sequence_LeftLeg.Append(DOTween.To(() => jointPinLeftLeg.targetPos, x => jointPinLeftLeg.targetPos = x, jointPinLeftLeg.oriPos + new Vector3(0,0,-0.05f), 0.5f).SetEase(Ease.OutQuad));
            //sequence_LeftLeg.Append(DOTween.To(() => jointPinLeftLeg.targetPos, x => jointPinLeftLeg.targetPos = x, jointPinLeftLeg.oriPos, 0.5f).SetEase(Ease.InOutQuad));
            //sequence_LeftLeg.OnComplete(() => { jointPinLeftLeg.targetPos = jointPinLeftLeg.oriPos; });
            sequence_LeftLeg.Play();

            Sequence sequence_jointPinNeck = DOTween.Sequence();
            sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos + new Vector3(0,0,0.1f), 0.5f).SetEase(Ease.OutQuad));
            //sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos, 0.5f).SetEase(Ease.InOutQuad));
            //sequence_jointPinNeck.OnComplete(() => { jointPinNeck.targetPos = jointPinNeck.oriPos; });
            sequence_jointPinNeck.Play();

            VirtualCamCtrl.Instance.ShakeCamera();
        }

        public void DoJointPinAnimationMoveBackwardFailed()
        {

            Sequence sequence_RightLeg = DOTween.Sequence();
            sequence_RightLeg.Append(DOTween.To(() => jointPinRightLeg.targetPos, x => jointPinRightLeg.targetPos = x, jointPinRightLeg.oriPos + new Vector3(0,0f,-0.2f), 0.5f).SetEase(Ease.OutQuad));
            //sequence_RightLeg.Append(DOTween.To(() => jointPinRightLeg.targetPos, x => jointPinRightLeg.targetPos = x, jointPinRightLeg.oriPos, 0.5f).SetEase(Ease.InOutQuad));
            //sequence_RightLeg.OnComplete(() => { jointPinRightLeg.targetPos = jointPinRightLeg.oriPos; });
            sequence_RightLeg.Play();
        
            Sequence sequence_jointPinNeck = DOTween.Sequence();
            sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos + new Vector3(0,0,-0.2f), 0.5f).SetEase(Ease.OutQuad));
            //sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos, 0.5f).SetEase(Ease.InOutQuad));
            //sequence_jointPinNeck.OnComplete(() => { jointPinNeck.targetPos = jointPinNeck.oriPos; });
            sequence_jointPinNeck.Play();
        }

        public void DoBackToOriginal()
        {
            Sequence sequence_LeftLeg = DOTween.Sequence();
            sequence_LeftLeg.Append(DOTween.To(() => jointPinLeftLeg.targetPos, x => jointPinLeftLeg.targetPos = x, jointPinLeftLeg.oriPos, 0.5f).SetEase(Ease.OutQuad));
            sequence_LeftLeg.OnComplete(() => { jointPinLeftLeg.targetPos = jointPinLeftLeg.oriPos; });
            sequence_LeftLeg.Play();
            
            Sequence sequence_RightLeg = DOTween.Sequence();
            sequence_RightLeg.Append(DOTween.To(() => jointPinRightLeg.targetPos, x => jointPinRightLeg.targetPos = x, jointPinRightLeg.oriPos, 0.5f).SetEase(Ease.OutQuad));
            sequence_RightLeg.OnComplete(() => { jointPinRightLeg.targetPos = jointPinRightLeg.oriPos; });
            sequence_RightLeg.Play();
            
            Sequence sequence_jointPinNeck = DOTween.Sequence();
            sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos, 0.5f).SetEase(Ease.OutQuad));
            sequence_jointPinNeck.OnComplete(() => { jointPinNeck.targetPos = jointPinNeck.oriPos; });
            sequence_jointPinNeck.Play();

            if (fishingNetCtrl.gameObject.activeSelf)
            {
                Sequence sequence_fishingNet = DOTween.Sequence();
                sequence_fishingNet.Append(DOTween.To(() => fishingNetCtrl.offsetX, x => fishingNetCtrl.offsetX = x, 0, 0.5f).SetEase(Ease.OutQuad));
                sequence_fishingNet.OnComplete(() => { fishingNetCtrl.offsetX = 0; });
                sequence_fishingNet.Play();
            }
        }

        public void DoJointPinAnimationMoveForwardTrapped()
        {
            Sequence sequence_jointPinNeck = DOTween.Sequence();
            sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos + new Vector3(0,0,0.8f), 0.5f).SetEase(Ease.OutQuad));
            //sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos, 0.5f).SetEase(Ease.InOutQuad));
            //sequence_jointPinNeck.OnComplete(() => { jointPinNeck.targetPos = jointPinNeck.oriPos; });
            sequence_jointPinNeck.Play();
        
            Sequence sequence_fishingNet = DOTween.Sequence();
            sequence_fishingNet.Append(DOTween.To(() => fishingNetCtrl.offsetX, x => fishingNetCtrl.offsetX = x, -0.2f, 0.5f).SetEase(Ease.OutQuad));
            //sequence_fishingNet.Append(DOTween.To(() => fishingNetCtrl.offsetX, x => fishingNetCtrl.offsetX = x, 0, 0.5f).SetEase(Ease.InOutQuad));
            //sequence_fishingNet.OnComplete(() => { fishingNetCtrl.offsetX = 0; });
            sequence_fishingNet.Play();
        }
    
        public void DoJointPinAnimationMoveBackwardTrapped()
        {
            Sequence sequence_jointPinNeck = DOTween.Sequence();
            sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos + new Vector3(0,0,-0.8f), 0.5f).SetEase(Ease.OutQuad));
            //sequence_jointPinNeck.Append(DOTween.To(() => jointPinNeck.targetPos, x => jointPinNeck.targetPos = x, jointPinNeck.oriPos, 0.5f).SetEase(Ease.InOutQuad));
            //sequence_jointPinNeck.OnComplete(() => { jointPinNeck.targetPos = jointPinNeck.oriPos; });
            sequence_jointPinNeck.Play();
        
            Sequence sequence_fishingNet = DOTween.Sequence();
            sequence_fishingNet.Append(DOTween.To(() => fishingNetCtrl.offsetX, x => fishingNetCtrl.offsetX = x, 0.2f, 0.5f).SetEase(Ease.OutQuad));
            //sequence_fishingNet.Append(DOTween.To(() => fishingNetCtrl.offsetX, x => fishingNetCtrl.offsetX = x, 0, 0.5f).SetEase(Ease.InOutQuad));
            //sequence_fishingNet.OnComplete(() => { fishingNetCtrl.offsetX = 0; });
            sequence_fishingNet.Play();
        }
    }
}
