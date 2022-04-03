using UnityEngine;

namespace WADE.Codes.InputMrg
{
    public class InputVFX : MonoBehaviour
    {
        public float canvasDist = 1f;

        private bool isFollowing = true;
        public ParticleSystem ps0;
        public ParticleSystem ps1;
        // Start is called before the first frame update
        void Start()
        {
            var ps0Main = ps0.main;
            ps0Main.simulationSpace = ParticleSystemSimulationSpace.Custom;
            ps0Main.customSimulationSpace = WADEGameMain.Instance.wadeCamera.transform;
            var ps1Main = ps1.main;
            ps1Main.simulationSpace = ParticleSystemSimulationSpace.Custom;
            ps1Main.customSimulationSpace = WADEGameMain.Instance.wadeCamera.transform;
        }

        // Update is called once per frame
        void Update()
        {
            if (!isFollowing)
            {
                return;
            }
            Vector3 screenPoint = Input.mousePosition;
            screenPoint.z = canvasDist; //distance of the plane from the camera
            transform.position = WADEGameMain.Instance.wadeCamera.ScreenToWorldPoint(screenPoint);
        }

        public void Disappear()
        {
            isFollowing = false;
            var em = ps0.emission;
            em.enabled = false;
            GameObject.Destroy(gameObject,0.5f);
        }
    
    }
}
