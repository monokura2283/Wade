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
        public AcceptanceItemBodyCtrl _body;
        public AcceptanceShakingTrigger _shakingTrigger;
        #endregion
        private void Start()
        {
            _body = GetComponentInChildren<AcceptanceItemBodyCtrl>();
            _shakingTrigger = GetComponentInChildren<AcceptanceShakingTrigger>();
        }
    }
}
