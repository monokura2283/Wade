using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class AcceptanceShakingTrigger : MonoBehaviour
{
    [SerializeField]private GameObject connectedModel;


    private AcceptanceItemBaseCtrl acceptanceItemBaseCtrl;

    // Start is called before the first frame update
    void Start()
    {
        acceptanceItemBaseCtrl = connectedModel.GetComponent<AcceptanceItemBaseCtrl>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 28)
        {
            Debug.Log("shaking");
            acceptanceItemBaseCtrl.StartShaking();
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 28)
        {
            Debug.Log("stop shaking");
            acceptanceItemBaseCtrl.StopShaking();
        }
    }
}
