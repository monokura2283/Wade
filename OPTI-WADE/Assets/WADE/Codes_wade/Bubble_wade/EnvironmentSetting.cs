using UnityEngine;
using WADE.Codes.SoundSystem;

namespace WADE.Codes.Bubble
{
    [CreateAssetMenu(menuName = "WADE/EnvironmentSettingAsset")]
    public class EnvironmentSetting:ScriptableObject
    {
        [Header("Skaybox")]
        public Material SkyboxMaterial;
        public Color RealtimeShadowColor;

        [Header("Fog")] public bool IsFogOpen;
        public FogMode FogMode;
        public Color FogColor;
        public float Density;

        public EnvironmentSetting(Material skyboxMaterial, Color realtimeShadowColor, bool isFogOpen, FogMode mode, Color fogColor, float density )
        {
            SkyboxMaterial = skyboxMaterial;
            RealtimeShadowColor = realtimeShadowColor;
            IsFogOpen = isFogOpen;
            FogColor = fogColor;
            FogMode = mode;
            Density = density;
        }
    }
}