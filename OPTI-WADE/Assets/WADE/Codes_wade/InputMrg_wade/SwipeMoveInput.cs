using System;
using UnityEngine;
using UnityEngine.Events;
using Vector2 = UnityEngine.Vector2;

namespace WADE.Codes_wade.InputMrg_wade
{
    public class SwipeMoveInput : MonoBehaviour {

        private Vector2 startTouchPosition, swipeDelta;
        private bool tap , swipeLeft, swipeRight = false;
        private float DeadzoneRange = 10f;
        public bool isDragging { get; set; }
        public UnityEvent SwipeLeftEvent = new UnityEvent();
        public UnityEvent SwipeRightEvent = new UnityEvent();


        private void Start()
        {
            
        }


        // Update is called once per frame
        private void Update()
        {
            tap = swipeLeft = swipeRight = false;
            #region Standalone Inputs

            if (Input.GetMouseButtonDown(0))
            {
                tap = true;
                isDragging = true;
                startTouchPosition = Input.mousePosition;
            }else if (Input.GetMouseButtonUp(0))
            {
                isDragging = false;
                Reset();
            }

            #endregion

            #region Touch Input

            if (Input.touchCount > 0)
            {
                if (Input.touches[0].phase == TouchPhase.Began)
                {
                    tap = true;
                    isDragging = true;
                    startTouchPosition = Input.touches[0].position;
                }else if (Input.touches[0].phase == TouchPhase.Ended || Input.touches[0].phase == TouchPhase.Canceled)
                {
                    isDragging = false;
                    Reset();
                }
            }
            #endregion

             swipeDelta = Vector2.zero;
            if (isDragging)
            {
                if (Input.touchCount > 0)
                {
                    swipeDelta = Input.touches[0].position - startTouchPosition;
                }else if (Input.GetMouseButton(0))
                {
                    swipeDelta = (Vector2) Input.mousePosition - startTouchPosition;
                }
            }
            //Debug.Log(swipeDelta.magnitude);
            if (swipeDelta.magnitude > DeadzoneRange)
            {
                float x = swipeDelta.x;
                {
                    if (x < 0)
                    {
                        swipeLeft = true;
                        SwipeLeftEvent.Invoke();
                    }
                    else
                    {
                        swipeRight = true;
                        SwipeRightEvent.Invoke();
                    }
                }
                Reset();
            }
        
        }


        private void Reset()
        {
            tap = false;
            isDragging = false;
            startTouchPosition = swipeDelta = Vector2.zero;
        }
    }
}
