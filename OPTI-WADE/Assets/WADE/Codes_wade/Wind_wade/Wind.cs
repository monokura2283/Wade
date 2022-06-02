using System;
using System.Collections.Generic;
using UnityEngine;
using WADE.Codes_wade.Core_wade;

namespace WADE.Codes.Wind
{
	public class Wind : MonoBehaviour {
	
		List<Rigidbody> rigidbodiesInWindZoneList = new List<Rigidbody>();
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

		private void OnTriggerEnter(Collider other)
		{
			Rigidbody objectRigid = other.gameObject.GetComponent<Rigidbody>();
			if(objectRigid != null && !other.gameObject.isStatic )
				rigidbodiesInWindZoneList.Add(objectRigid);
		}
		
		private void OnTriggerExit(Collider col)
		{
			Rigidbody objectRigid = col.gameObject.GetComponent<Rigidbody>();
			if (objectRigid != null)
				rigidbodiesInWindZoneList.Remove(objectRigid);
		}

		private void FixedUpdate()
		{
			for (int i = 0; i < rigidbodiesInWindZoneList.Count; i++)
			{
				var rigid = rigidbodiesInWindZoneList[i];
				if(rigid == null || !rigid.gameObject.activeSelf) continue;
				if (onlyAffectInteractableItems)
				{
					var interTag = rigid.GetComponent<InteractableItem>();
					if (interTag != null && interTag.enabled)
					{
						//	Debug.Log(rigid.name);
						rigidbodiesInWindZoneList[i].AddForce(lift * windDirection, ForceMode.Impulse);
					}
				}
			}

			rigidbodiesInWindZoneList.RemoveAll(a => a == null || a.gameObject == null);
		}

		void OnDrawGizmos(){
			Gizmos.color = Color.cyan;
			Gizmos.DrawLine (transform.position, transform.position + windDirection * 1.0f);
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere (transform.position, 0.1f);
		}
	}
}
