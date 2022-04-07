
using System;
using UnityEngine;
using WADE.Codes.Character;
using WADE.Codes_wade.Character_wade;

namespace WADE.Codes.Triggers
{
    public class AngerTrigger : MonoBehaviour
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
