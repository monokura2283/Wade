using DG.Tweening;
using UnityEngine;

namespace WADE.Codes_wade.ItemsCtrl_wade.BubbleTest_wade
{
    public class BubbleTestScript : MonoBehaviour
    {
    
        private float size = 1;
        private Vector3 originalScale;
        [SerializeField] private GameObject bubbleExplosionParticle;
    
        // Start is called before the first frame update
        void Start()
        {
            originalScale = transform.localScale;
            bubbleExplosionParticle = transform.Find("BubbleExplosionParticle").gameObject;
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        private void FixedUpdate()
        {
            GetComponent<Rigidbody>().AddForce(new Vector3(0,5,0));
        }

        public void TouchBubble()
        {
            if (size >= 1.4f)
            {
                size += 0.03f;
                transform.
                    DOScale(originalScale * size, 0.03f)
                    .OnComplete(() =>
                    {
                        Destroy(gameObject);
                    });
                var _ps = bubbleExplosionParticle.GetComponent<ParticleSystem>();
                var _ps_shape = _ps.shape;
                _ps_shape.radius = originalScale.x * size / 2f;
                bubbleExplosionParticle.gameObject.SetActive(true);
            }
            else
            {
                size += 0.2f;
                transform.DOScale(originalScale * size, 0.5f).SetEase(Ease.OutBack);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.gameObject.name == "LeftTrigger")
            {
                GetComponent<Rigidbody>().AddForce(new Vector3(2,0,0));
            }
            else if (other.gameObject.name == "RightTrigger")
            {
                GetComponent<Rigidbody>().AddForce(new Vector3(-2,0,0));
            }
            else if (other.gameObject.name == "TopTrigger")
            {
                GetComponent<Rigidbody>().AddForce(new Vector3(0,-20,0));
            }
        }
    }
}
