using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace WADE.Codes_wade.Character_wade
{
    public class OnHandCharacter : MonoBehaviour
    {
        public Transform hands0;

        private bool isSync = false;

        private float deltaY = 0;
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            if (isSync)
            {
                transform.position = new Vector3(transform.position.x, hands0.position.y + deltaY, transform.position.z);
            }
        }

        public void EnableSyncWithHand()
        {
            deltaY = transform.position.y - hands0.position.y;
            isSync = true;
        }

        public void DisableSyncWithHand()
        {
            isSync = false;
        }
    }
}

