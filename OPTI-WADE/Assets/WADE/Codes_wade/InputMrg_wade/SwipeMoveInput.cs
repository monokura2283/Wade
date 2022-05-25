using System;
using Lean.Touch;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Vector2 = UnityEngine.Vector2;

namespace WADE.Codes_wade.InputMrg_wade
{
    public class SwipeMoveInput : MonoBehaviour {

     
        public UnityEvent SwipeLeftEvent = new UnityEvent();
        public UnityEvent SwipeRightEvent = new UnityEvent();
        
        private Vector2 delta = Vector2.zero;
        public TextMeshProUGUI text;



        public void HandleSwipe( Vector2 finalDelta)
        {
            // text.text = finalDelta.ToString();
            {
                float x = finalDelta.x;
                {
                    if (x < 0)
                    {
                        SwipeLeftEvent.Invoke();
                    }
                    else
                    {
                        SwipeRightEvent.Invoke();
                    }
                }
            }
        }

       
    }
}
