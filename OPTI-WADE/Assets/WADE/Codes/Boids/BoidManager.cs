using UnityEngine;

namespace WADE.Codes.Boids
{
    public class BoidManager : MonoBehaviour
    {
        const int threadGroupSize = 1024;
        public BoidSettings settings;
        Boid[] boids;

        void Start()
        {
            boids = FindObjectsOfType<Boid>();
            foreach (Boid b in boids)
            {
                b.Initialize(settings, null);
            }
        }
        
        void Update () {
            if (boids != null) {

                int numBoids = boids.Length;
                var boidData = new BoidData[numBoids];

                for (int i = 0; i < boids.Length; i++) {
                    boidData[i].position = boids[i].position;
                    boidData[i].direction = boids[i].forward;
                }

                var viewRadius = settings.perceptionRadius;
                var avoidRadius = settings.avoidanceRadius;
                for (int i = 0; i < boidData.Length; i++)
                {
                    for (int indexB = 0; indexB < numBoids; indexB ++) {
                        if (i != indexB) {
                            var boidB = boidData[indexB];
                            Vector3 offset = boidB.position - boidData[i].position;
                            float sqrDst = offset.x * offset.x + offset.y * offset.y + offset.z * offset.z;

                            if (sqrDst < viewRadius * viewRadius) {
                                boidData[i].numFlockmates += 1;
                                boidData[i].flockHeading += boidB.direction;
                                boidData[i].flockCentre += boidB.position;

                                if (sqrDst < boids[i].transform.localScale.x * boids[indexB].transform.localScale.x) {
                                    boidData[i].avoidanceHeading -= offset / sqrDst;
                                }
                            }
                        }
                    }

                }

                for (int i = 0; i < boids.Length; i++) {
                    boids[i].avgFlockHeading = boidData[i].flockHeading;
                    boids[i].centreOfFlockmates = boidData[i].flockCentre;
                    boids[i].avgAvoidanceHeading = boidData[i].avoidanceHeading;
                    boids[i].numPerceivedFlockmates = boidData[i].numFlockmates;
                    boids[i].UpdateBoid ();
                }

            }
        }
        
        public struct BoidData {
            public Vector3 position;
            public Vector3 direction;

            public Vector3 flockHeading;
            public Vector3 flockCentre;
            public Vector3 avoidanceHeading;
            public int numFlockmates;
        }
    }
}