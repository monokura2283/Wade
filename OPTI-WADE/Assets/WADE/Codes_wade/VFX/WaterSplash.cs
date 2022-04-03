using UnityEngine;

namespace WADE.Codes.VFX
{
    public class WaterSplash : MonoBehaviour
    {
        private void Start()
        {
            Destroy(gameObject,3.5f);
        }
    }
}
