using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColorEvent : MonoBehaviour
{
    [SerializeField]private GameObject ColorProcessingGlobal;

    [SerializeField]private GameObject BWProcessing;

    [SerializeField] private GameObject Ocean_Plane;
    [SerializeField] private GameObject Ocean_Upper;

    [SerializeField] private Material Ocean_Plane_AfterMaterial;
    [SerializeField] private Material Ocean_Upper_AfterMaterial;

    [SerializeField] private GameObject SpaceBg;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        //change pp
        ColorProcessingGlobal.SetActive(false);
        BWProcessing.SetActive(true);
        //change mat
        Ocean_Plane.GetComponent<MeshRenderer>().material = Ocean_Plane_AfterMaterial;
        Ocean_Upper.GetComponent<MeshRenderer>().material = Ocean_Upper_AfterMaterial;
        //show space bg
        SpaceBg.SetActive(true);
    }
}
