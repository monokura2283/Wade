using System;
using UnityEngine;
using WADE.Codes_wade.Character_wade;

namespace WADE.Codes.Character
{
    public class SwipeDetection : MonoBehaviour
    {
        private CharacterMove _characterMove;

        private void Start()
        {
            _characterMove = GetComponentInParent<CharacterMove>();
        }

        private void Update()
        {
            if (Input.GetMouseButtonUp(0))
            {
                _characterMove.validSwipe = false;
            }
        }
    }
}
