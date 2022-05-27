using UnityEngine;
using WADE.Codes.Bubble;

namespace WADE.Codes.GameMrgs
{
    public  class SettingManager
    {
        // wade setting
        private EnvironmentSetting _environment;
        
        private EnvironmentSetting _cachedDefaultSetting;
        
        public SettingManager(EnvironmentSetting setting)
        {
            _environment = setting;
        }

        /// <summary>
        ///  dynamic change setting in runtime for WADE project
        /// </summary>
        public void BuildSetting()
        {
            BuildPhysicsSetting();
            BuildEnvironmentLighting();
        }

        /// <summary>
        ///  set lighting parameters for WADE project
        /// </summary>
        private void BuildEnvironmentLighting()
        {
            
            // cache default lighting setting
            _cachedDefaultSetting = ScriptableObject.CreateInstance<EnvironmentSetting>();

            RenderSettings.skybox = _environment.SkyboxMaterial;
            RenderSettings.subtractiveShadowColor = _environment.RealtimeShadowColor;
            RenderSettings.fog = _environment.IsFogOpen;
            RenderSettings.fogMode = _environment.FogMode;
            RenderSettings.fogColor = _environment.FogColor;
            RenderSettings.fogDensity = _environment.Density;
            RenderSettings.ambientIntensity = _environment.Intensity;

        }

        /// <summary>
        ///  set gravity to default value
        ///  set collision matrix to default value - enable every layers
        ///  set lighting to last cached values
        /// </summary>
        public  void ResetDefault()
        {
            //physics
            Physics.gravity = new Vector3(0, -9.81f, 0);
            //collision matrix
            for (int i = 0; i < 32; i++)
            {
                for (int j = 0; j < 32; j++)
                {
                    Physics.IgnoreLayerCollision(i,j,false);
                }
            }
            // lighting settings
            RenderSettings.skybox = _cachedDefaultSetting.SkyboxMaterial;
            RenderSettings.subtractiveShadowColor = _cachedDefaultSetting.RealtimeShadowColor;
            RenderSettings.fog = _cachedDefaultSetting.IsFogOpen;
            RenderSettings.fogMode = _cachedDefaultSetting.FogMode;
            RenderSettings.fogColor = _cachedDefaultSetting.FogColor;
            RenderSettings.fogDensity = _cachedDefaultSetting.Density;
        }
        private void BuildPhysicsSetting()
        {
            Physics.gravity = new Vector3(0, 9.81f, 0);
           
            //bubble layer
            for (int i = 0; i < 32; i++)
            {
                Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Bubble,i,true);
                Physics.IgnoreLayerCollision((int)LayerRecord.Layers.BubbleWall,i,true);
            }
            for (int i = 0; i < 32; i++)
            {
                Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Character,i,true);
            }
            
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Bubble,(int)LayerRecord.Layers.Bubble,false);
            
            //floor layer
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Floor,(int)LayerRecord.Layers.Character,true);
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Floor,(int)LayerRecord.Layers.CharacterBone,true);
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Floor,(int)LayerRecord.Layers.Floor,true);
            //character layer
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Character,(int)LayerRecord.Layers.Default,false);
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Character,(int)LayerRecord.Layers.IgnoreRaycast,false);
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Character,(int)LayerRecord.Layers.Character,false);
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Character,(int)LayerRecord.Layers.Character,false);
            //water
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Water,(int)LayerRecord.Layers.TransparentFX,true);
            //bubble
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Bubble,(int)LayerRecord.Layers.Character,false);
            Physics.IgnoreLayerCollision((int)LayerRecord.Layers.Bubble,(int)LayerRecord.Layers.BubbleWall,false);

            var ignoreRaycastLayer = 1 << (int) LayerRecord.Layers.IgnoreRaycast; 
            var waterLayer = 1 << (int) LayerRecord.Layers.Water;
        }
    }
}