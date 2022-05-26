using UnityEngine;
using WADE.Codes_wade.Core_wade;

namespace WADE.Codes.Wind
{
	public class Wind : MonoBehaviour {
	
		public Vector3 windDirection = new Vector3(1,1,0);
		public float lift = 30.0f;
		public bool onlyAffectInteractableItems = false;

		void Start(){
			if (GetComponent<Collider> ()) {
				GetComponent<Collider>().isTrigger = true; //Force Trigger
			}
			lift = lift / 100.0f;
			windDirection = windDirection.normalized;
		}
	
		void OnTriggerStay(Collider other){
			if(other.GetComponent<Rigidbody>()){
				if (onlyAffectInteractableItems) {
					if (other.GetComponent<InteractableItem> ()) {
						other.GetComponent<Rigidbody> ().AddForce (lift * windDirection, ForceMode.Impulse);
					}
				} else {
					other.GetComponent<Rigidbody> ().AddForce (lift * windDirection, ForceMode.Impulse);
				}
			}
		}

		void OnDrawGizmos(){
			Gizmos.color = Color.cyan;
			Gizmos.DrawLine (transform.position, transform.position + windDirection * 1.0f);
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere (transform.position, 0.1f);
		}
	}
}
