using UnityEngine;

namespace WADE.Codes.Boids
{
    public class BoidSpawner : MonoBehaviour
    {
        // Start is called before the first frame update
        public enum GizmoType { Never, SelectedOnly, Always }

        public Boid prefab;
        public float spawnRadius = 10;
        public int spawnCount = 10;
        public Color colour;
        public GizmoType showSpawnRegion;

        void Awake () {
            for (int i = 0; i < spawnCount; i++) {
                Vector3 pos = transform.position + Random.insideUnitSphere * spawnRadius;
                Boid boid = Instantiate (prefab);
                boid.transform.position = pos;
                var size = Random.Range(1, 3f);
                boid.transform.localScale = Vector3.one * size;
                boid.transform.forward = Random.insideUnitCircle;
            }
        }

        private void OnDrawGizmos () {
            if (showSpawnRegion == GizmoType.Always) {
                DrawGizmos ();
            }
        }

        void OnDrawGizmosSelected () {
            if (showSpawnRegion == GizmoType.SelectedOnly) {
                DrawGizmos ();
            }
        }

        void DrawGizmos () {

            Gizmos.color = new Color (colour.r, colour.g, colour.b, 0.3f);
            Gizmos.DrawSphere (transform.position, spawnRadius);
        }
    }
}
