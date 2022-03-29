using System;
using UnityEngine;
using WADE.Codes.Character;

namespace WADE.Codes.Triggers.WallTriggers
{
    [RequireComponent(typeof(Collider))]
    public class WallTriggerWithDestination : MonoBehaviour
    {
        [SerializeField] private bool moveInXY = false;
        [SerializeField] private Transform destination;
        [SerializeField] private float speed = -1;
        [SerializeField] private bool isBackTrigger = false;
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
                //check direction
                if (isBackTrigger && character.Mover.movementToward == MovementToward.Right)
                {
                    return;
                }
            
                if(!isBackTrigger && character.Mover.movementToward == MovementToward.Left)
                {
                    return;
                }
                
                if (!moveInXY)
                {
                    character.Mover.MoveToInX(destination.position, speed);
                }
                else
                {
                    character.Mover.MoveToInXY(destination.position, speed);
                }
               
            }
        }
    }
}
