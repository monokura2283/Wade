using System;
using UnityEngine;
using WADE.Codes.Character;

namespace WADE.Codes.Triggers.WallTriggers
{
    [RequireComponent(typeof(Collider))]
    public class WallTriggerWithDestination : MonoBehaviour
    {
        [SerializeField] private Transform destination;
        [SerializeField] private float speed = -1;
        private void OnTriggerEnter(Collider other)
        {
            if (destination == null)
            {
                return;
            }
            // check character
            var character =  other.GetComponent<WADECharacterController>();
            if (character != null)
            {
               character.Mover.MoveToInX(destination.position, speed);
            }
        }
    }
}
