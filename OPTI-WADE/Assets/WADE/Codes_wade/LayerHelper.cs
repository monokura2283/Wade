using System;
using UnityEngine;

namespace WADE.Codes
{
    public  class LayerHelper:MonoBehaviour
    {
        public LayerRecord.Layers layer;
        
        private void Awake()
        {
            gameObject.layer = (int)layer;
        }
        private void OnValidate()
        {
            gameObject.layer = (int)layer;
        }
    }
}