using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;
using DG.Tweening;


namespace WADE.Codes.VFX
{
    public class StairsVFX : MonoBehaviour
    {
        private MeshRenderer[] meshRenderers;
        private float[] oriYs;
        private bool[] isInPositions;

        private Transform player;
        // Start is called before the first frame update
        void Start()
        {
            meshRenderers = GetComponentsInChildren<MeshRenderer>();
            oriYs = new float[meshRenderers.Length];
            isInPositions = new bool[meshRenderers.Length];
            for (int i = 0; i < meshRenderers.Length; i++)
            {
                oriYs[i] = meshRenderers[i].transform.position.y;
                isInPositions[i] = true;
            }
            player = WADECharacterController.Instance.transform;
        }

        // Update is called once per frame
        void Update()
        {
            for (int i = 0; i < meshRenderers.Length; i++)
            {
                meshRenderers[i].material.SetVector("_LightPosition",player.position);
                if (Mathf.Abs(meshRenderers[i].transform.position.x - player.position.x) < 1.1f)
                {
                    if (!isInPositions[i])
                    {
                        meshRenderers[i].transform.DOMoveY(oriYs[i], 1f).SetEase(Ease.OutCubic);
                        isInPositions[i] = true;
                    }
                    
                }
                else
                {
                    if (isInPositions[i])
                    {
                        meshRenderers[i].transform.DOMoveY(oriYs[i]+0.4f, 1f).SetEase(Ease.InCubic);
                        isInPositions[i] = false;
                    }
                    
                }
            }
        }
    }
}

