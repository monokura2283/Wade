using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class BargainItemGreyOut : MonoBehaviour
    {
        public void GreyOut()
        {
            var mrs = GetComponentsInChildren<MeshRenderer>();
            foreach (var child in mrs)
            {
                child.material.DOFloat(1, "_GreyTransition", 1f);
            }

            ;
        }
    }
}

