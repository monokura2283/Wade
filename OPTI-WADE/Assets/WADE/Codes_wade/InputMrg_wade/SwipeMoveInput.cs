using System;
using Lean.Touch;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Vector2 = UnityEngine.Vector2;

namespace WADE.Codes_wade.InputMrg_wade
{
    public class SwipeMoveInput : MonoBehaviour {

     
        public UnityEvent<Vector2> SwipeLeftEvent = new UnityEvent<Vector2>();
        public UnityEvent<Vector2> SwipeRightEvent = new UnityEvent<Vector2>();
        public UnityEvent<LeanFinger> FingerUpEvent = new UnityEvent<LeanFinger>();
        
        
        private Vector2 delta = Vector2.zero;
        public TextMeshProUGUI text;
        private bool canInvoke = false;
        private Vector2 beginPosition;
        public  void OnEnable()
        {
            // Hook into the events we need
            LeanTouch.OnFingerDown  += OnFingerDown;
            LeanTouch.OnFingerUpdate += OnFingerUpdate;
            LeanTouch.OnFingerUp  += OnFingerUp;
        }

        

        public  void OnDisable()
        {
            // Unhook the events
            LeanTouch.OnFingerDown  -= OnFingerDown;
            LeanTouch.OnFingerUpdate -= OnFingerUpdate;
            LeanTouch.OnFingerUp  -= OnFingerUp;
        }

        private void OnFingerDown(LeanFinger obj)
        {
           
            beginPosition = obj.ScreenPosition;
            canInvoke = true;
        }
        private void OnFingerUpdate(LeanFinger obj)
        {
            var delta =  obj.ScreenPosition - beginPosition;
            var distance = Vector2.Distance(obj.ScreenPosition,  beginPosition);
            if (distance > 3)
            {
                HandleSwipe(delta);
            }
        }

        private void OnFingerUp(LeanFinger obj)
        {
            canInvoke = false;
        }

        /// <summary>
        ///  delta based on screen position 
        /// </summary>
        /// <param name="finalDelta"></param>
        public void HandleSwipe( Vector2 finalDelta)
        {
            if (!canInvoke) return;
            // text.text = finalDelta.ToString();
            {
                float x = finalDelta.x;
                {
                    if (x < 0)
                    {
                        SwipeLeftEvent.Invoke(finalDelta);
                    }
                    else
                    {
                        SwipeRightEvent.Invoke(finalDelta);
                    }
                }
            }
        }

       
    }
}
