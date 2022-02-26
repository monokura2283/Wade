using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using WADE.Codes.Gameplay;

namespace WADE.Codes.ItemsCtrl
{
    public class AngerItemBaseCtrl : MonoBehaviour
    {
        public bool cleared = false;
        [SerializeField]        
        private int collisionMaxCount = 3; // 

        public int CollisionMaxCount => collisionMaxCount;

        void CleanSelf()
        {
            Destroy(gameObject);
        }

        public void CrushItem(Vector3 destination)
        {
            cleared = true;
            GetComponent<Collider>().enabled = false;
            var rigidbody = GetComponent<Rigidbody>();
            if (rigidbody != null)
            {
                rigidbody.velocity = Vector3.zero;
                rigidbody.Sleep();
            }
            // float
            transform.DOMove(destination, 1.3f).OnComplete(() =>
            {
                CleanSelf();
                var stage = (AngerGameStage) WADEGameMain.Instance.currentStage;
                stage.CollectItem();
            });
        }
    }
    
    
}
