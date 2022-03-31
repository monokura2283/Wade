using UnityEngine;

namespace WADE.Codes.GameMrgs
{
    public  class SettingManager
    {

        public void BuildSetting()
        {
            BuildPhysicsSetting();
        }
        public  void ResetDefault()
        {
            Physics.gravity = new Vector3(0, -9.81f, 0);
        }
        private void BuildPhysicsSetting()
        {
            Physics.gravity = new Vector3(0, 9.81f, 0);
        }
    }
}