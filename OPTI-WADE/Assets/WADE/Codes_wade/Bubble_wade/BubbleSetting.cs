using UnityEngine;
using UnityEngine.Serialization;

namespace WADE.Codes.Bubble
{
    [CreateAssetMenu(menuName = "WADE/BubbleSettingAsset")]
    public class BubbleSetting : ScriptableObject
    {
        [Header ("Collisions")]
        public LayerMask obstacleMask;
        
        public float cohesionWeight = 1;
        public float maxSteerForce = 8;
        public float avoidanceRadius = 1;
        public float minSpeed = 0;
        public float maxSpeed = 5;
        
        [Header("Range")]
        public Vector2 xRangeVector2 = new Vector2(-23.48f, -26.225f);
        public Vector2 yRangeVector2 = new Vector2(0, 1.62f);

        [Header("Field Force Weight - screen base")] 
        public float screenUpForceWeight = .2f;
        public float collisionForceWeight = .5f;
        public float downOutBackForceWeight = 5f;
        public float upOutBackForceWeight = 5f;

        [Header("Respawn")]
        public float respawnMinSize = .7f;
        public float respawnMaxSize = 1.5f;
    }
}
