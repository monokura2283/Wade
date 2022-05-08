using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace WADE.Codes.Character
{
    public class SpacesuitBackpack : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {
            if (transform.parent.parent.parent.parent.name == "Model-Ragdoll")
            {
                GetComponent<MeshRenderer>().enabled = false;
            }
            else
            {
                GetComponent<MeshRenderer>().enabled = true;
            }
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}

