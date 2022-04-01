using UnityEngine;

namespace WADE.Codes
{
    public static class LayerRecord
    {
        public enum Layers
        {
            Default = 0,
            TransparentFX = 1,
            IgnoreRaycast = 2,
            Layer3 = 3,
            Water = 4,
            UI = 5,
            PostProcessing = 6,
            BubbleWall = 26,
            Bubble = 27,
            CharacterBone = 28,
            Floor = 29,
            CharacterBlocker = 30,
            Character = 31,
        }
    }
}