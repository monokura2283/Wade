using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Core;

namespace WADE.Codes.ItemsCtrl
{
    public class DepressionSpawner:MonoBehaviourSingleton<DepressionSpawner>
    {

        [SerializeField]private GameObject lineRenderer;
        [Header("包围线 - 连接点生成小球")] [SerializeField] private List<Transform> _boundList = new List<Transform>();

        [Header("Bubble预制体")]
        [SerializeField] private DepressionItemBaseCtrl prefab;
        [SerializeField] private GameObject root = null;
        [SerializeField] private List<GameObject> container;
        public void SpawnBubble()
        {
            container = new List<GameObject>();
            if (root == null)
            {
                root = new GameObject("root_bubble");
            }
            for (int i = 0; i < _boundList.Count; i++)
            {
              var bubble =   Instantiate(prefab.gameObject, _boundList[i].position, prefab.transform.rotation, root.transform);
              container.Add(bubble);
            }
        }
        
        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            for (int i = 0; i < _boundList.Count - 1; i++)
            {
                Gizmos.DrawLine(_boundList[i].position, _boundList[i + 1].position);
            }
            
            
            if (lineRenderer == null)
            {
                lineRenderer = new GameObject("line renderer");
            }

            if (lineRenderer.GetComponent<LineRenderer>() == null)
            {
                lineRenderer.AddComponent<LineRenderer>();
            }

            var lr = lineRenderer.GetComponent<LineRenderer>();
            var positions = _boundList.ConvertAll(a => a.transform.position);
            lr.startWidth = 0;
            lr.endWidth = 0.014f;
            lr.positionCount = positions.Count;
            lr.SetPositions(positions.ToArray());
        }
        
    }
}