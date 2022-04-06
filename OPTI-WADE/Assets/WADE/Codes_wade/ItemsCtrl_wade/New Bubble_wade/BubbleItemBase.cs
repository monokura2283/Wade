using DG.Tweening;
using MoreMountains.NiceVibrations;
using UnityEngine;
using WADE.Codes;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.SoundSystem_wade;

namespace WADE.Codes_wade.ItemsCtrl_wade.New_Bubble_wade
{
    public class BubbleItemBase : MonoBehaviour
    {
    
        private float size = 1;
        private Vector3 originalScale;
        [SerializeField] private GameObject bubbleExplosionParticlePrefab;
        [SerializeField] private GameObject bubblePrefab;

        [SerializeField] private SoundEventAsset bubbleGrowSoundEvent;
        [SerializeField] private SoundEventAsset bubblePopSoundEvent;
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
                //respawn
                RespawnBeforeDestroy();
                //sfx
                SoundManager.PlayAudio(bubblePopSoundEvent);
                //VIB
                MMVibrationManager.Haptic(HapticTypes.MediumImpact);
            }
            else
            {
                size += 0.2f;
                transform.DOScale(originalScale * size, 0.5f).SetEase(Ease.OutBack);
                //sfx
                SoundManager.PlayAudio(bubbleGrowSoundEvent);
                //VIB
                MMVibrationManager.Haptic(HapticTypes.LightImpact);
            }
            
            //destroy
            if (transform.position.y < -10f)
            {
                Destroy(gameObject);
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

        public void RespawnBeforeDestroy()
        {
            
            //calculate Y
            var bubbleR = originalScale.x / 2f;
            RaycastHit[] hits = Physics.SphereCastAll(transform.position, bubbleR, Vector3.up, 10f);
            var farHitBubbleY = hits[hits.Length - 1].transform.position.y;
            var farHitBubbleR = hits[hits.Length - 1].transform.localScale.x/2f;
            var respawnY = Mathf.Max(farHitBubbleY + farHitBubbleR + bubbleR, 3f);
            //instantiate
            var obj = GameObject.Instantiate(bubblePrefab, transform.parent);
            obj.transform.position = new Vector3(transform.position.x, respawnY, transform.position.z);
            obj.transform.rotation = Quaternion.identity;
            obj.transform.localScale = originalScale;
        }
        
        
    }
}
