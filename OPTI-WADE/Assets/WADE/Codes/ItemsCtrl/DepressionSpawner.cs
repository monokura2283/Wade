using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Boids;
using WADE.Codes.Core;
using Random = UnityEngine.Random;

namespace WADE.Codes.ItemsCtrl
{
    public class DepressionSpawner:MonoBehaviourSingleton<DepressionSpawner>
    {
        [SerializeField] private bool drawGizmos = false;
        [SerializeField]private GameObject lineRenderer;
        [Header("包围线 - 连接点生成小球")] [SerializeField] private List<Transform> _boundList = new List<Transform>();

        [Header("Bubble预制体")]
        [SerializeField] private DepressionItemBaseCtrl prefab;
        [SerializeField] private GameObject root = null;
        [SerializeField] private List<DepressionItemBaseCtrl> container;
        [SerializeField] private List<float> targetRadius;
        [SerializeField] private float maxPointDistance;
        [SerializeField] private float minPointDistance;

        [Header("角色中心点")] [SerializeField] private Transform centerTarget;

        public Vector2 xRangeVector2 = new Vector2(-23.48f,-26.225f);
        public Vector2 YRangeVector2 = new Vector2(0,1.62f);
        
        private bool isLoaded = false;
        private Action onRemoveItem;
        private Vector3 respawnPosition;

        [SerializeField] private float totalArea;
        private void Start()
        {
            xRangeVector2 = new Vector2(-23.48f,-26.225f);
            YRangeVector2 = new Vector2(0,1.62f);
        }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                SpawnBubble();
            }
        }
        public void SpawnBubble()
        {
            container = new List<DepressionItemBaseCtrl>();
            targetRadius = new List<float>();

            InitializeBoundBoxParas();
            InitilizeRadius();
            
            if (root == null)
            {
                root = new GameObject("root_bubble");
            }
            for (int i = 0; i < _boundList.Count; i++)
            {
              var bubble =   Instantiate(prefab.gameObject, _boundList[i].position, prefab.transform.rotation, root.transform).GetComponent<DepressionItemBaseCtrl>();
              bubble.gameObject.name = $"{i} _ bubble";
              container.Add(bubble);
              bubble.WakeUp(targetRadius[i] * 2,centerTarget,xRangeVector2,YRangeVector2,SumUpArea);
            }
            isLoaded = true;
        }

        void SumUpArea(float area)
        {
            totalArea += area;
        }
        private void InitializeBoundBoxParas()
        {
            var segmentDistances = new List<float>(); 
            for (int i = 0; i < _boundList.Count - 1; i++)
            {
                segmentDistances.Add(Vector2.Distance(_boundList[i].position, _boundList[i + 1].position));
            }

            minPointDistance = float.MaxValue;
            maxPointDistance = float.MinValue;
            for (int i = 0; i < segmentDistances.Count; i++)
            {
                var dist = segmentDistances[i];
                minPointDistance = minPointDistance < dist ? minPointDistance : dist;
                maxPointDistance = maxPointDistance > dist ?  maxPointDistance : dist;
                
            }
        }
        /// <summary>
        ///  always pick half point 
        /// </summary>
        /// <param name="pointIndex"></param>
        /// <returns></returns>
        private void InitilizeRadius()
        {
            for (int pointIndex = 0; pointIndex < _boundList.Count; pointIndex++)
            {
                // only cares the 2nd point
                if (pointIndex == 0)
                {
                    int round = 1;
                    var fPoint =  _boundList[pointIndex];
                    var sPoint =  _boundList[pointIndex +1];
                    var dist = Vector2.Distance(fPoint.position, sPoint.position);
                    var r = dist / 2 + Random.Range(-dist / 2f, dist / 2f);
                    var remain = dist - r;
                    var minR = minPointDistance / 2;
                    var maxR = maxPointDistance / 2;
                    while (r < minR|| r > maxR || remain < minR || remain > maxR)
                    {
                        r = dist / 2 + Random.Range(-dist / (2 + 2 * round), dist / (2 + 2 * round));
                        remain = dist - r;
                        round++;
                    }
                    targetRadius.Add(r);
                }
                else
                {
                    var fPoint =  _boundList[pointIndex - 1];
                    var sPoint =  _boundList[pointIndex];
                    var dist = Vector2.Distance(fPoint.position, sPoint.position);
                    var r = dist - targetRadius[pointIndex - 1];
                    targetRadius.Add(r);
                }
            }
        }
        

        private void FixedUpdate()
        {
            if(!isLoaded) return;
        
            for (int i = 0; i < container.Count; i++)
            {
                container[i].UpdateMovement(); 
            }
        }

        public void RemoveItem(DepressionItemBaseCtrl depressionItemBaseCtrl)
        {
            container.Remove(depressionItemBaseCtrl);
            respawnPosition = depressionItemBaseCtrl.position;
            respawnPosition.y = 2;
            if (CurrentBubbleArea() < totalArea)
            {
                var bubble =   Instantiate(prefab.gameObject,respawnPosition, prefab.transform.rotation, root.transform).GetComponent<DepressionItemBaseCtrl>();
                bubble.gameObject.name = $"{container.Count} _ bubble";
                container.Add(bubble);
                bubble.WakeUp(Random.Range(0.7f, 1.5f),centerTarget,xRangeVector2,YRangeVector2,null);
            }
        }


        private float CurrentBubbleArea()
        {
            var total = 0f;
            foreach (var itemBaseCtrl in container)
            {
                total += itemBaseCtrl.GetColliderArea();
            }

            return total;
        }
        
        private void ReSpawnNewBubble()
        {
            
        }
    }
}