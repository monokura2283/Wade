using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Helpers;
using WADE.Codes.ItemsCtrl;

public class TestBubbleStage : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //Check if we are hovering over Rigidbody, if so, select it
            var selectObject =   GetObjectFromMouseClick();
            var selectedRigidbody = selectObject?.GetComponent<Rigidbody>();
            if (selectedRigidbody)
            {
                var depressionItem = selectedRigidbody.GetComponent<BubbleTestScript>();
                if (depressionItem != null ) 
                {
                    depressionItem.ToucheBubble();
                }
            }
        }
    }
    
    public GameObject GetObjectFromMouseClick()
    {
        RaycastHit hitInfo = new RaycastHit();
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        bool hit = Physics.Raycast(ray, out hitInfo);
        if (hit)
        {
            if (hitInfo.collider.gameObject)
            {
                var selectionDistance = Vector3.Distance(ray.origin, hitInfo.point);
                var originalScreenTargetPosition = Camera.main.
                    ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, selectionDistance));
                var originalRigidbodyPos = hitInfo.collider.transform.position;
                return hitInfo.collider.gameObject;
            }
        }
        return null;
    }
}
