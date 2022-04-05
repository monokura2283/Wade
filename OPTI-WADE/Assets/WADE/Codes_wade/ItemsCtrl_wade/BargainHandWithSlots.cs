using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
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

    public bool IsInRange(Vector3 position)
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

    public void CatchFeather(GameObject feather)
    {
        //todo: feather swing down animation
        feather.transform.parent = slotList[GetFeathersCount()];
        featherList[GetFeathersCount()] = feather;
        feather.transform.DOLocalMove(Vector3.zero, 1f).SetEase(Ease.InCubic).OnComplete(() =>
        {
            UpdateBalance();
        });
    }

    public void RemoveFeather(GameObject feather)
    {
        for (int i = 0; i < featherList.Capacity; i++)
        {
            if (featherList[i] == feather)
            {
                featherList[i] = null;
            }
        }
        UpdateFeathersInSlots();
        UpdateBalance();
    }

    void UpdateFeathersInSlots()
    {
        for (int i = 0; i < featherList.Capacity; i++)
        {
            if (featherList[i] == null && featherList[i+1] != null)
            {
                featherList[i] = featherList[i + 1];
                featherList[i + 1] = null;
            }
        }
        
        for (int i = 0; i < featherList.Capacity; i++)
        {
            if (featherList[i] != null)
            {
                featherList[i].transform.parent = slotList[i];
                featherList[i].transform.DOLocalMove(Vector3.zero, 0.3f).SetEase(Ease.InCubic);
            }
        }
    }

    private void UpdateBalance()
    {
        //todo: update balance
    }



}
