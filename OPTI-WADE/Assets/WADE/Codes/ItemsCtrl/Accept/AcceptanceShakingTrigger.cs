using UnityEngine;

namespace WADE.Codes.ItemsCtrl.Accept
{
    public class AcceptanceShakingTrigger : MonoBehaviour
    {
        [SerializeField]private GameObject connectedModel;

        private AcceptanceItemBodyCtrl _acceptanceItemBodyCtrl;

        void Start()
        {
            _acceptanceItemBodyCtrl = connectedModel.GetComponent<AcceptanceItemBodyCtrl>();
        }


        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == 28)
            {
                Debug.Log("shaking");
                //_acceptanceItemBodyCtrl.StartShaking();
            }
        }
    
        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == 28)   
            {
                Debug.Log("stop shaking");
                //_acceptanceItemBodyCtrl.StopShaking();
            }
        }
    }
}
