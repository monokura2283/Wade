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
        public bool canTriggerAfterTurningAround = true;
        private void OnTriggerEnter(Collider other)
        {
            TriggeredEvent(other);
        }

        public void TriggeredEvent(Collider other)
        {
            if (destination == null)
            {
                return;
            }
            // check character
            var character =  other.GetComponent<WADECharacterController>();

            
            
            if (character != null)
            {
                print(transform.name);
                print(character);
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
