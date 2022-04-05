using System;
using UnityEngine;

namespace WADE.Codes
{
    public  class LayerHelper:MonoBehaviour
    {
        public LayerRecord.Layers layer;
        
        private void Start()
        {
            gameObject.layer = (int)layer;
        }
        private void Reset()
        {
            gameObject.layer = (int)layer;
        }
    }
}