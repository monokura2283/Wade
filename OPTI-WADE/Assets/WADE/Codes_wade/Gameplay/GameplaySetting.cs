using System;
using UnityEngine;
using WADE.Codes.Core;

namespace WADE.Codes.Gameplay
{
    public class GameplaySetting : MonoBehaviourSingleton<GameplaySetting>
    {
        private void Awake()
        {
            WADEGameMain.Instance._setting = this;
        }
    }
}
