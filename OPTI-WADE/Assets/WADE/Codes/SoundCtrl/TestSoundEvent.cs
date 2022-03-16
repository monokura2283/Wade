using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestSoundEvent : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            GetComponent<SoundEvent>().Play(0.5f,1f,0.5f,2f);
        }
    }
}
