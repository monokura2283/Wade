using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes_wade.Util_wade.Extents_wade;

namespace WADE.Codes_wade.Character_wade
{
    public class AddFixedRagdoll : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {
            transform.Find("Model-Ragdoll").AddComponent<FixedRagdoll>();
            transform.Find("Model-Ragdoll").GetChild(0).AddComponent<FixedRagdoll>();
        }


    }
}




