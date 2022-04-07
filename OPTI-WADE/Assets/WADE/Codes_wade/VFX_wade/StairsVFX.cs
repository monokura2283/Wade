using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;


namespace WADE.Codes.VFX
{
    public class StairsVFX : MonoBehaviour
    {
        private MeshRenderer[] meshRenderers;

        private Transform player;
        // Start is called before the first frame update
        void Start()
        {
            meshRenderers = GetComponentsInChildren<MeshRenderer>();
            player = WADECharacterController.Instance.transform;
        }

        // Update is called once per frame
        void Update()
        {
            foreach (var child in meshRenderers)
            {
                child.material.SetVector("_LightPosition",player.position);
            }
        }
    }
}

