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
              bubble.WakeUp(targetRadius[i] * 2,centerTarget,xRangeVector2,YRangeVector2);
            }

            isLoaded = true;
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
        
        private void OnDrawGizmos()
        {
            if (drawGizmos)
            {
                Gizmos.color = Color.red;
                for (int i = 0; i < _boundList.Count - 1; i++)
                {
                    Gizmos.DrawLine(_boundList[i].position, _boundList[i + 1].position);
                }
            }
            
            Gizmos.color = Color.yellow;
            var directions = new Vector3[300];

            // float goldenRatio = (1 + Mathf.Sqrt (5)) / 2;
            // float angleIncrement = Mathf.PI * 2 * goldenRatio;
            //
            // for (int i = 0; i < 600; i++) {
            //     float t = (float) i / 600;
            //     float inclination = Mathf.Acos (1 - 2 * t);
            //     float azimuth = angleIncrement * i;
            //
            //     float x = Mathf.Sin (inclination) * Mathf.Cos (azimuth);
            //     float y = Mathf.Sin (inclination) * Mathf.Sin (azimuth);
            //     float z = 0;
            //     directions[i] = new Vector3 (x, y, z);
            //     Gizmos.DrawLine(Vector3.zero, directions[i]);
            // }
            //
       
           
        }


        private void FixedUpdate()
        {
            if(!isLoaded) return;
            
            var up = YRangeVector2.x;
            var down = YRangeVector2.y;
            var left = xRangeVector2.x;
            var right = xRangeVector2.y;
            int numBoids = container.Count;
            
            
            
           
            for (int i = 0; i < container.Count; i++)
            {
                var currentBubble = container[i];
                var vel = currentBubble.velocity;
                var isCollided = false;
                // field force
                if ( currentBubble.position.y > up && currentBubble.position.y < down)
                {
                    var dist = Mathf.Abs(currentBubble.position.y - up);
                    // _rigidbody.MovePosition(transform.position + Vector3.down * (dist * dist) * Time.fixedDeltaTime);
                    vel = Vector3.down * dist * dist;
                }

                // // // collision 
                // for (int indexB = 0; indexB < numBoids; indexB++)
                // {
                //     if (i != indexB)
                //     {
                //         var boidB = container[indexB];
                //         Vector3 offset = boidB.position - currentBubble.position;
                //         float sqrDst = offset.x * offset.x + offset.y * offset.y; // only cares about xy plane
                //         var nonInter = (boidB.BodySize / 2 + currentBubble.BodySize / 2);
                //         if (offset.magnitude < nonInter )
                //         {
                //             isCollided = true;
                //             break;
                //         }
                //     }
                // }
                container[i].velocity = vel; 
                container[i].UpdateMovement(); 
            }
            
            
            
            for (int i = 0; i < container.Count; i++) {
             
            }
            
        }
    }
}