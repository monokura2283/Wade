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
        public Vector3 oriRot;

        void Awake()
        {
            targetPos = oriPos = transform.localPosition;
            oriRot = transform.localRotation.eulerAngles;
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
            transform.localRotation = Quaternion.Euler(oriRot);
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
