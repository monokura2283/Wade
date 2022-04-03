using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Rendering.PostProcessing;

namespace WADE.Codes.Gameplay
{
    public class AcceptanceLogicState:BaseLogicState
    {
        [SerializeField]
        private GameObject colorfulProcessing;
        [SerializeField]
        private GameObject blackWhiteProcessing;

        private Bloom bloom = null;

        private void Start()
        {
            blackWhiteProcessing.GetComponent<PostProcessVolume>().profile.TryGetSettings(out bloom);
            bloom.intensity.value = 0;
        }

        public void SwitchColorPostProcessing(bool isColorOn)
        {
            colorfulProcessing.SetActive(isColorOn);
            blackWhiteProcessing.SetActive(!isColorOn);
        }

        private Tweener tweener = null;
        public void TweenBlackWhiteProcessingBloomIntensity(float intensity, float duration)
        {
            if (tweener != null)
            {
                tweener.Kill();
            }
            tweener = DOTween.To(() => bloom.intensity.value, x => bloom.intensity.value = x, intensity, duration);
        }

    }
}