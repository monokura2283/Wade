using System;
using Lean.Touch;
using UnityEngine;
using UnityEngine.Events;
using Vector2 = UnityEngine.Vector2;

namespace WADE.Codes_wade.InputMrg_wade
{
    public class SwipeMoveInput : MonoBehaviour {

     
        public UnityEvent SwipeLeftEvent = new UnityEvent();
        public UnityEvent SwipeRightEvent = new UnityEvent();
        
        private Vector2 delta = Vector2.zero;

        // protected virtual void OnEnable()
        // {
        //     // Hook into the events we need
        //     LeanTouch.OnFingerSwipe  += HandleFingerSwipe;
        // }
        //
        // protected virtual void OnDisable()
        // {
        //     // Unhook the events
        //     LeanTouch.OnFingerSwipe  -= HandleFingerSwipe;
        // }

        // private void HandleFingerSwipe(LeanFinger finger)
        // {
        //     HandleSwipe(finger, finger.StartScreenPosition, finger.ScreenPosition);
        // }

        public void HandleSwipe( Vector2 finalDelta)
        {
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
