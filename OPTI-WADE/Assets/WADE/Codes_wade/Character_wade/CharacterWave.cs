using UnityEngine;

namespace WADE.Codes.Character
{
    public class CharacterWave : MonoBehaviour
    {
      
        // Update is called once per frame
        void Update()
        {
            transform.position = new Vector3(transform.position.x, -0.19f, transform.position.z);
        }
    }
}
