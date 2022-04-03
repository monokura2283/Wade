using System.Collections;
using FIMSpace.FProceduralAnimation;
using UnityEngine;

namespace WADE.Codes.Character
{
    public class Ragd_PostAttach : MonoBehaviour
    {
        public Joint joint;
        public RagdollAnimator ragdoll;
        private Transform tr;
        public Vector3 oriPos;
        public Vector3 targetPos;

        void Awake()
        {
            targetPos = oriPos = transform.localPosition;
            if (joint == null) joint = GetComponentInChildren<Joint>();

            if (joint.connectedBody != null)
                tr = joint.connectedBody.transform;
        }

        void Start()
        {
            StartCoroutine(DelayedStart());
        }

        private void FixedUpdate()
        {
            transform.localPosition = targetPos;
        }

        IEnumerator DelayedStart()
        {
            yield return null;
            if (ragdoll != null)
            {
                Transform bone = ragdoll.Parameters.GetRagdollDummyBoneByAnimatorBone(tr);
                if (bone != null)
                {
                    Rigidbody rigidBody = bone.GetComponent<Rigidbody>();
                    joint.connectedBody = rigidBody;
                }
            }
        }
    }
}
