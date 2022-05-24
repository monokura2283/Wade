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


        protected virtual void OnEnable()
        {
            // Hook into the events we need
            LeanTouch.OnFingerSwipe  += HandleFingerSwipe;
        }

        protected virtual void OnDisable()
        {
            // Unhook the events
            LeanTouch.OnFingerSwipe  -= HandleFingerSwipe;
        }

        private void HandleFingerSwipe(LeanFinger finger)
        {
            HandleSwipe(finger, finger.StartScreenPosition, finger.ScreenPosition);
        }

        private void HandleSwipe(LeanFinger finger, Vector2 screenFrom, Vector2 screenTo)
        {
            var finalDelta = screenTo - screenFrom;
            //Debug.Log(swipeDelta.magnitude);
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
