using UnityEngine;
using WADE.Codes.SoundSystem;
using WADE.Codes_wade.Core_wade;
using WADE.Codes_wade.SoundSystem_wade;

namespace WADE.Codes.Triggers
{
    public class WaterTrigger : MonoBehaviour
    {
        [SerializeField] private SoundEventAsset impactWaterSubtleSoundEvent;
        [SerializeField] private SoundEventAsset impactWaterMedianSoundEvent;
        [SerializeField] private SoundEventAsset impactWaterOutSoundEvent;

        [SerializeField] private GameObject waterSplashPrefab_S;
        [SerializeField] private GameObject waterSplashPrefab_M;
        [SerializeField] private GameObject waterSplashPrefab_L;

        private float waterSplashParticleY = -0.195f;
    
        private float speedSubtleLimit = -0.2f;
        private float speedMedianLimit = -1f;
        private float speedOutLimit = 0.2f;
       
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<InteractableItem>() != null)
            {
                var _speedY = other.GetComponent<Rigidbody>().velocity.y;
                //into water
                if(_speedY <= speedSubtleLimit && _speedY > speedMedianLimit)
                {
                    SoundManager.PlayAudio(impactWaterSubtleSoundEvent, Mathf.Min(1, (speedSubtleLimit - _speedY)/(speedSubtleLimit - speedMedianLimit)));
                    //vfx
                    var vfx = GameObject.Instantiate(waterSplashPrefab_S,
                        new Vector3(other.transform.position.x, waterSplashParticleY, other.transform.position.z),
                        Quaternion.identity);
                    vfx.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
                }
                else if (_speedY <= speedMedianLimit)
                {
                    SoundManager.PlayAudio(impactWaterMedianSoundEvent, Mathf.Min(1, (speedMedianLimit - _speedY) + 0.5f));
                
                    if (speedMedianLimit - _speedY > 0.5f)
                    {
                        //vfx
                        var vfx =  GameObject.Instantiate(waterSplashPrefab_L,
                            new Vector3(other.transform.position.x, waterSplashParticleY, other.transform.position.z),
                            Quaternion.identity);
                        vfx.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
                    }
                    else
                    {
                        //vfx
                        var vfx = GameObject.Instantiate(waterSplashPrefab_M,
                            new Vector3(other.transform.position.x, waterSplashParticleY, other.transform.position.z),
                            Quaternion.identity);
                        vfx.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
                        
                    }
                }
            }
            else if (other.GetComponent<ItemFragments>() != null)
            {
                var _speedY = other.GetComponent<Rigidbody>().velocity.y;
                //into water
                if(_speedY <= speedSubtleLimit && _speedY > speedMedianLimit)
                {
                    SoundManager.PlayAudio(impactWaterSubtleSoundEvent, Mathf.Min(1, (speedSubtleLimit - _speedY)/(speedSubtleLimit - speedMedianLimit)));
                    //vfx
                    var vfx = GameObject.Instantiate(waterSplashPrefab_S,
                        new Vector3(other.transform.position.x, waterSplashParticleY, other.transform.position.z),
                        Quaternion.identity);
                    vfx.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
                }
                else if (_speedY <= speedMedianLimit)
                {
                    SoundManager.PlayAudio(impactWaterMedianSoundEvent, Mathf.Min(1, (speedMedianLimit - _speedY) + 0.5f));
                
                    if (speedMedianLimit - _speedY > 0.5f)
                    {
                        //vfx
                        var vfx =  GameObject.Instantiate(waterSplashPrefab_L,
                            new Vector3(other.transform.position.x, waterSplashParticleY, other.transform.position.z),
                            Quaternion.identity);
                        vfx.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
                    }
                    else
                    {
                        //vfx
                        var vfx =   GameObject.Instantiate(waterSplashPrefab_M,
                            new Vector3(other.transform.position.x, waterSplashParticleY, other.transform.position.z),
                            Quaternion.identity);
                        vfx.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
                    }
                }
            }
        
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<InteractableItem>() != null)
            {
                var _speedY = other.GetComponent<Rigidbody>().velocity.y;
                //out of water
                if (_speedY >= speedOutLimit)
                {
                    SoundManager.PlayAudio(impactWaterOutSoundEvent, Mathf.Min(1, (_speedY - speedOutLimit) * 0.2f + 0.1f));
                    //vfx
                   var vfx = GameObject.Instantiate(waterSplashPrefab_S,
                        new Vector3(other.transform.position.x, waterSplashParticleY, other.transform.position.z),
                        Quaternion.identity);
                    vfx.transform.parent = WADEGameMain.Instance._instanceRoot.transform;
                }
            }
        }
    }
}
