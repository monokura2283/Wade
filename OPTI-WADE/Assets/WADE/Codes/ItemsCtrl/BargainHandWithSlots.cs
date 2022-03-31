using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BargainHandWithSlots : MonoBehaviour
{
    public bool isLeftHand = false;
    private int slotsMaxNumber = 5;
    public List<Transform> slotList;
    private List<GameObject> featherList;

    public Transform handsCenterMark;
    
    private float seaPlaneY = -0.2f;

    private float extraHeightAboveTopFeather = 0.1f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    int GetFeathersCount()
    {
        int count = 0;
        foreach (var child in featherList)
        {
            if (child != null)
            {
                count++;
            }
        }

        return count;
    }

    public bool isInRange(Vector3 position)
    {
        if (isLeftHand)
        {
            return (position.y > seaPlaneY) &&
                   (position.y < (slotList[GetFeathersCount() - 1].transform.position.y + extraHeightAboveTopFeather)) &&
                   (position.x > handsCenterMark.GetSiblingIndex());
        }
        else
        {
            return (position.y > seaPlaneY) &&
                   (position.y < (slotList[GetFeathersCount() - 1].transform.position.y + extraHeightAboveTopFeather)) &&
                   (position.x < handsCenterMark.GetSiblingIndex());
        }
    }
    
    
}
