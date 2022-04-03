using DG.Tweening;
using UnityEngine;
using WADE.Codes;

namespace WADE.Codes_wade.ItemsCtrl_wade.New_Bubble_wade
{
    public class BubbleItemBase : MonoBehaviour
    {
    
        private float size = 1;
        private Vector3 originalScale;
        [SerializeField] private GameObject bubbleExplosionParticlePrefab;
    
        // Start is called before the first frame update
        void Start()
        {
            originalScale = transform.localScale;
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        private void FixedUpdate()
        {
            GetComponent<Rigidbody>().AddForce(new Vector3(0,-0.5f,0));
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
                var bubbleExplosionParticle =
                    Instantiate(bubbleExplosionParticlePrefab, transform.position, Quaternion.identity);
                bubbleExplosionParticle.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
                var _ps = bubbleExplosionParticle.GetComponent<ParticleSystem>();
                var _ps_shape = _ps.shape;
                _ps_shape.radius = originalScale.x * size / 2f;
            
            }
            else
            {
                size += 0.2f;
                transform.DOScale(originalScale * size, 0.5f).SetEase(Ease.OutBack);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.gameObject.name == "LeftSoftWall")
            {
                GetComponent<Rigidbody>().AddForce(new Vector3(-1,0,0));
            }
            else if (other.gameObject.name == "RightSoftWall")
            {
                GetComponent<Rigidbody>().AddForce(new Vector3(1,0,0));
            }
            else if (other.gameObject.name == "TopSoftWall")
            {
                GetComponent<Rigidbody>().AddForce(new Vector3(0,5,0));
            }
        }
    }
}
