using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes;

public class OceanSideCtrl : MonoBehaviour
{
    public Camera mainCam;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var pos = transform.position;
        pos.x = mainCam.transform.position.x;
        transform.position = pos;
    }
}
