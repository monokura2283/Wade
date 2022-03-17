using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColorEvent : MonoBehaviour
{
    [SerializeField]private GameObject ColorProcessingGlobal;

    [SerializeField]private GameObject BWProcessing;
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
        ColorProcessingGlobal.SetActive(false);
        BWProcessing.SetActive(true);
    }
}
