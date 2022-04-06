using DG.Tweening;
using UnityEngine;
using WADE.Codes.Core;
using WADE.Codes_wade.Character_wade;

namespace WADE.Codes.Character
{
    public class WADECharacterController : MonoBehaviourSingleton<WADECharacterController>
    {
        private Vector3 lastPosition;
        
      
        /// <summary>
        ///  character move mono behavior
        /// </summary>
        private CharacterMove characterMover ;

        /// <summary>
        ///  get mover controller
        /// </summary>
        /// <returns></returns>
        public CharacterMove Mover
        {
            get;
            set;
        }
        
        /// <summary>
        ///  whether can move
        /// </summary>
        public bool CanManualMove
        {
            get => Mover.CanManualMove;
            set => Mover.CanManualMove = value;
        } 
        public bool CanManualTurn
        {
            get => Mover.CanManualTurn;
            set => Mover.CanManualTurn = value;
        } 
        
        private void Awake()
        {
            lastPosition = transform.position;
        }

        public void ResetLastPosition()
        {
            transform.position = lastPosition;
        } 
        public void UpdateLastPosition()
        {
             lastPosition = transform.position;
        }

        public void MakeFixed()
        {
            GetComponent<Rigidbody>().isKinematic = true;
        }

        public void RaiseUp()
        {
            transform.DOMove(transform.position - Vector3.up * .2f, 1);
        }
        
    }
}
