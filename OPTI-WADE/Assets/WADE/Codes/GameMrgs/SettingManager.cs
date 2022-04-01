using UnityEngine;

namespace WADE.Codes.GameMrgs
{
    public  class SettingManager
    {

        public void BuildSetting()
        {
            BuildPhysicsSetting();
        }
        public  void ResetDefault()
        {
            Physics.gravity = new Vector3(0, -9.81f, 0);
            for (int i = 0; i < 32; i++)
            {
                for (int j = 0; j < 32; j++)
                {
                    Physics.IgnoreLayerCollision(i,j,false);
                }
            }
            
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