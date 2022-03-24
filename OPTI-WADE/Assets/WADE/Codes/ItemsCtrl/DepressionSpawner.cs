using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Core;

namespace WADE.Codes.ItemsCtrl
{
    public class DepressionSpawner:MonoBehaviourSingleton<DepressionSpawner>
    {

        [Header("包围线 - 连接点生成小球")] [SerializeField] private List<Transform> _boundList = new List<Transform>();

        [Header("Bubble预制体")]
        [SerializeField] private DepressionItemBaseCtrl prefab;

        // local x [-2, 1]
        public void SpawnBubble()
        {
                
        }
        
        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            for (int i = 0; i < _boundList.Count - 1; i++)
            {
                Gizmos.DrawLine(_boundList[i].position, _boundList[i + 1].position);
            }
       
        }
        
    }
}