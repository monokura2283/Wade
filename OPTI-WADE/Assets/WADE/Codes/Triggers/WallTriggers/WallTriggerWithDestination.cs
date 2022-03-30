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

        public bool isAddedOnce = false;
        private WADECharacterController _player;
        
        private void OnTriggerEnter(Collider other)
        {
            if (null == other.GetComponent<WADECharacterController>())
            {
                return;
            }
            
            if(_player == null) _player =other.GetComponent<WADECharacterController>();
            // bind event if need
            if (canTriggerAfterTurningAround)
            {
                _player.Mover.RoatationCallBack.AddListener(MoveToDestination);
                isAddedOnce = true;
            }
            
            
            TriggeredEvent(other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (null == other.GetComponent<WADECharacterController>())
            {
                return;
            }
            if(_player == null) _player =other.GetComponent<WADECharacterController>();
            
            if (canTriggerAfterTurningAround)
            {
                isAddedOnce = false;
                _player.Mover.RoatationCallBack.RemoveListener(MoveToDestination);
            }
        }

        public void TriggeredEvent(Collider other)
        {
            if (destination == null)
            {
                return;
            }
            
            MoveToDestination(_player);
        }

        private void MoveToDestination(WADECharacterController character)
        {
            if (character == null)
            {
                character = _player;
            }
            
            if (character != null)
            {
                print(transform.name);
                print(character);
                //check direction
                if (isBackTrigger && character.Mover.movementToward == MovementToward.Right)
                {
                    return;
                }

                if (!isBackTrigger && character.Mover.movementToward == MovementToward.Left)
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


        private void OnTriggerStay(Collider other)
        {
            var character =  other.GetComponent<WADECharacterController>();
            
        }
    }
}
