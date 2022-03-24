using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathTest : MonoBehaviour
{

    public List<Transform> _list;
    public List<Transform> _Spherelist;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 5; i < _list.Count ; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.transform.position = _list[i].position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        for (int i = 0; i < 4; i++)
        {
            Gizmos.DrawLine(_list[i].position, _list[i + 1].position);
        }
        Gizmos.color = Color.red;
        for (int i = 5; i < _list.Count - 1; i++)
        {
            Gizmos.DrawLine(_list[i].position, _list[i + 1].position);
        }
       
    }
}
