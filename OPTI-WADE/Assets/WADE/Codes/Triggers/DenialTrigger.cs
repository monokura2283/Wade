using System;
using UnityEngine;

namespace WADE.Codes.Triggers
{
    public class DenialTrigger : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.transform.GetComponent<CharacterMove>() != null)
            {
                WADEGameMain.Instance.SwitchNext();
                WADECharacterController.Instance.RaiseUp();
                transform.gameObject.SetActive(false);
                Debug.Log($"switch next");
            }
        }
    }
}
