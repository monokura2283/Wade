using System;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Boids;

namespace WADE.Codes.Gameplay.BubbleMovement
{
    public class BubbleMovementManager : MonoBehaviour
    {
        private List<BubbleBoid> _boids = new List<BubbleBoid>();
        [SerializeField] private bool IsInBubbleMovementStart = false;
        public BoidSettings settings;
        private void Update()
        {
            if(!IsInBubbleMovementStart) return;
            
            int numBoids = _boids.Count;
            var boidData = new BubbleBoidData[numBoids];
            
            for (int i = 0; i < _boids.Count; i++) {
                boidData[i].position = _boids[i].position;
                boidData[i].direction = _boids[i].forward;
                boidData[i].size = _boids[i].size;
            }
            var viewRadius = settings.perceptionRadius;
         
            for (int i = 0; i < boidData.Length; i++)
            {
                var currentData = boidData[i];
                for (int indexB = 0; indexB < numBoids; indexB ++) {
                    if (i != indexB) {
                        var boidB = boidData[indexB];
                        Vector3 offset = boidB.position - currentData.position;
                        float sqrDst = offset.x * offset.x + offset.y * offset.y; // only cares about xy plane

                        if (sqrDst < viewRadius * viewRadius) {
                            currentData.numFlockmates += 1;
                            currentData.flockHeading += boidB.direction;
                            currentData.flockCentre += boidB.position;

                            // if (sqrDst <   * boidB.size ) {
                            //     boidData[i].avoidanceHeading -= offset / sqrDst;
                            // }
                        }
                    }
                }
            }
            
            
            for (int i = 0; i < _boids.Count; i++) {
                _boids[i].avgFlockHeading = boidData[i].flockHeading;
                _boids[i].centreOfFlockmates = boidData[i].flockCentre;
                _boids[i].avgAvoidanceHeading = boidData[i].avoidanceHeading;
                _boids[i].numPerceivedFlockmates = boidData[i].numFlockmates;
                _boids[i].UpdateBoid ();
            }
        }
    }
    
    
    public struct BubbleBoidData {
       
        public Vector3 position;
        public Vector3 direction;
        public Vector3 flockHeading;
        public Vector3 flockCentre;
        public Vector3 avoidanceHeading;
        public int numFlockmates;
        public float size;
    }
}
