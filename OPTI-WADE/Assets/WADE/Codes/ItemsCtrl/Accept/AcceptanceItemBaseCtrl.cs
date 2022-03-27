using System;
using UnityEngine;

namespace WADE.Codes.ItemsCtrl.Accept
{
    /// <summary>
    ///  work as a tag
    /// </summary>
    public class AcceptanceItemBaseCtrl : MonoBehaviour
    {
        #region components
        private AcceptanceItemBodyCtrl _body;
        private AcceptanceShakingTrigger _shakingTrigger;
        #endregion
        private void Awake()
        {
            _body = GetComponentInChildren<AcceptanceItemBodyCtrl>();
            _shakingTrigger = GetComponentInChildren<AcceptanceShakingTrigger>();
        }

        public void StartHolding()
        {
            _body.StartHolding();
        }

        public void StopHolding()
        {
         _body.StopHolding(); 
        }
        
    }
}
