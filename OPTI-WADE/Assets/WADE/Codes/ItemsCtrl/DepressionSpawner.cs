using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Core;

namespace WADE.Codes.ItemsCtrl
{
    public class DepressionSpawner:MonoBehaviourSingleton<DepressionSpawner>
    { 
        [Header("Bubble 发射原点")]
        [SerializeField] private Transform spawnEmitterPosition;
        [Header("Bubble预制体")]
        [SerializeField] private DepressionItemBaseCtrl prefab;

        // local x [-2, 1]
        
        public void SpawnBubble()
        {
                
        }
        
    }
}