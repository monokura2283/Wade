using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.SoundSystem_wade;

public class ChangeColorEvent : MonoBehaviour
{
    [SerializeField]private GameObject ColorProcessingGlobal;

    [SerializeField]private GameObject BWProcessing;

    [SerializeField] private GameObject Ocean_Plane;
    [SerializeField] private GameObject Ocean_Upper;

    [SerializeField] private Material Ocean_Plane_AfterMaterial;
    [SerializeField] private Material Ocean_Upper_AfterMaterial;

    [SerializeField] private GameObject SpaceBg;

    [SerializeField] private GameObject lightOri;
    [SerializeField] private GameObject lightAfter;

    [SerializeField] private SoundEventAsset changeToSpaceSound;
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
        var character =  other.GetComponent<WADECharacterController>();
        if (character != null)
        {
            ChangeColor();
        }
        
    }

    public void ChangeColor()
    {
        //change pp
        ColorProcessingGlobal.SetActive(false);
        BWProcessing.SetActive(true);
        //change fog
        RenderSettings.fogColor = new Color(17f/255f,17f/255f,17f/255f,1f);
        RenderSettings.fogDensity = 0.1f;
        //change mat
        Ocean_Plane.GetComponent<MeshRenderer>().material = Ocean_Plane_AfterMaterial;
        Ocean_Upper.GetComponent<MeshRenderer>().material = Ocean_Upper_AfterMaterial;
        //show space bg
        SpaceBg.SetActive(true);
        //sfx
        SoundManager.PlayAudio(changeToSpaceSound, transform);
            
        //change light
        lightOri.SetActive(false);
        lightAfter.SetActive(true);
            
        gameObject.GetComponent<Collider>().enabled = false;
    }
}
