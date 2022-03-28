using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes.Character;

namespace WADE.Codes.Triggers.WallTriggers
{
    [RequireComponent(typeof(Collider))]
    public class StopTrigger : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            // check character
            var character = other.GetComponent<WADECharacterController>();
            if (character != null)
            {
                character.Mover.StopMove();
            }
        }
    }
}
