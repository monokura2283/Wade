using UnityEngine;
using WADE.Codes;

namespace WADE.Codes_wade.InputMrg_wade
{
    public class InputVFX : MonoBehaviour
    {
        public float canvasDist = 1f;
        private bool isFollowing = true;
        public ParticleSystem ps0;
        public ParticleSystem ps1;

        private WADEGameMain _wadeGameMain;
        private Camera _camera;
        // Start is called before the first frame update
        void Start()
        {
            _wadeGameMain = WADEGameMain.Instance;
            _camera = _wadeGameMain.wadeCamera;
           Show();
        }

        // Update is called once per frame
        void Update()
        {
            if (!isFollowing || !WADEGameMain.Instance  || !_camera)
            {
                return;
            }
            Vector3 screenPoint = Input.mousePosition;
            screenPoint.z = canvasDist; //distance of the plane from the camera
            transform.position = _camera.ScreenToWorldPoint(screenPoint);
        }

        public void Disappear()
        {
            isFollowing = false;
            var em = ps0.emission;
            em.enabled = false;
            gameObject.SetActive(false);
        }

        public void Show()
        {
            isFollowing = true;
            var ps0Main = ps0.main;
            ps0Main.simulationSpace = ParticleSystemSimulationSpace.Custom;
            ps0Main.customSimulationSpace = _camera.transform;
            var ps1Main = ps1.main;
            ps1Main.simulationSpace = ParticleSystemSimulationSpace.Custom;
            ps1Main.customSimulationSpace =  _camera.transform;

            var em = ps0.emission;
            em.enabled = true;

            gameObject.SetActive(true);
        }
    }
}