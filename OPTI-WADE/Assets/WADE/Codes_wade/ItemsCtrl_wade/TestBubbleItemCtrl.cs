using DG.Tweening;
using UnityEngine;

namespace WADE.Codes_wade.ItemsCtrl_wade
{
    public class TestBubbleItemCtrl : MonoBehaviour
    {
    
        private float size = 1f;
        private Vector3 originalScale;
        private GameObject bubbleBody;
        private GameObject bubbleExplosionParticle;
    
        // Start is called before the first frame update
        void Start()
        {
        
            bubbleBody = transform.Find("BubbleBody").gameObject;
            bubbleExplosionParticle = transform.Find("BubbleExplosionParticle").gameObject;
        
            originalScale = bubbleBody.transform.localScale;
        
        }

    
        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                if (size >= 1.4f)
                {
                    size += 0.03f;
                    bubbleBody.transform.DOScale(originalScale * size, 0.03f).OnComplete(() =>
                    {
                        bubbleBody.SetActive(false);
                    });
                    var _ps = bubbleExplosionParticle.GetComponent<ParticleSystem>();
                    var _ps_shape = _ps.shape;
                    _ps_shape.radius = originalScale.x * size / 2f;
                
                    bubbleExplosionParticle.gameObject.SetActive(true);
                }
                else
                {
                    size += 0.2f;
                    bubbleBody.transform.DOScale(originalScale * size, 0.5f).SetEase(Ease.OutBack);
                }
            
            
            

            }
        }
    }
}
