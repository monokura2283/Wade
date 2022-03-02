using System;
using UnityEngine;
using WADE.Codes.Gameplay;
using WADE.Codes.ItemsCtrl;

namespace WADE.Codes.Triggers.Borders
{
    public class DenialBorder : MonoBehaviour
    {
        public BorderScreenPosition position;
        public static float duration = 1.5f;

        private void OnTriggerEnter(Collider other)
        {
            var itemCtrl = other.GetComponent<DenialItemCtrl>();
            if (itemCtrl != null)
            {
                if (WADEGameMain.Instance._setting != null)
                {
                    var setting = WADEGameMain.Instance._setting;
                    var backposition = setting.GetComponent<DenialGameLogicState>().GetBackPosition();
                    itemCtrl.ThrowBack(backposition);
                }
            }
        }


        public enum BorderScreenPosition
        {
            UP,
            DOWN,
            LEFT,
            RIGHT
        }
    }
}
