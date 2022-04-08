using DG.Tweening;
using UnityEngine;
using WADE.Codes.Character;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class FishingNetCtrl : MonoBehaviour
    {
        private bool trackCharacterX = false;
        public float offsetX = 0;
        private bool trackCharacterY = false;

        private float yOffset = 0f;
        // Start is called before the first frame update
        void Start()
        {
        
        }

        public void TrackCharacter()
        {
            trackCharacterX = true;
            //set collision
            CapsuleCollider[] capsuleColliders = new CapsuleCollider[1];
            capsuleColliders[0] = WADECharacterController.Instance.Mover.transform.GetComponent<CapsuleCollider>();
            transform.Find("Net").GetComponent<Cloth>().capsuleColliders = capsuleColliders;
            //set position
            transform.position = new Vector3(WADECharacterController.Instance.Mover.transform.position.x, transform.position.y,transform.position.z);
            transform.Find("Net").GetComponent<Cloth>().enabled = true;
            //trap animation
            transform.DOMoveY(0.4f, 2f).SetEase(Ease.InOutQuad).OnComplete(() =>
            {
                yOffset = transform.position.y - WADECharacterController.Instance.Mover.transform.position.y;
                trackCharacterY = true;
                //transform.Find("Net").GetComponent<Cloth>().externalAcceleration = new Vector3(0,-4f,0);
            });
        }

        private void Update()
        {
            if (trackCharacterX)
            {
                transform.DOMoveX(WADECharacterController.Instance.Mover.transform.position.x + offsetX, 0.2f);
            }

            if (trackCharacterY)
            {
                transform.DOMoveY(yOffset + WADECharacterController.Instance.Mover.transform.position.y, 0.01f);
            }
        

        }

        public void Disappear()
        {
            trackCharacterY = false;
            transform.DOMoveY(3f, 2f).OnComplete(() =>
            {
                trackCharacterX = false;
                gameObject.SetActive(false);
            });
        }
    }
}
