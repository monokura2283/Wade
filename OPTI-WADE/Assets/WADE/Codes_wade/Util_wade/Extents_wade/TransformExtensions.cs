using System;
using UnityEngine;

namespace WADE.Codes_wade.Util_wade.Extents_wade
{
    /// <summary>
    /// Extension methods for UnityEngine.Transform.
    /// </summary>
    public static class TransformExtensions
    {
        /// <summary>
        /// Makes the given game objects children of the transform.
        /// </summary>
        /// <param name="transform">Parent transform.</param>
        /// <param name="children">Game objects to make children.</param>
        public static void AddChildren(this Transform transform, GameObject[] children)
        {
            Array.ForEach(children, child => child.transform.parent = transform);
        }

        /// <summary>
        /// Makes the game objects of given components children of the transform.
        /// </summary>
        /// <param name="transform">Parent transform.</param>
        /// <param name="children">Components of game objects to make children.</param>
        public static void AddChildren(this Transform transform, Component[] children)
        {
            Array.ForEach(children, child => child.transform.parent = transform);
        }

        /// <summary>
        /// Sets the position of a transform's children to zero.
        /// </summary>
        /// <param name="transform">Parent transform.</param>
        /// <param name="recursive">Also reset ancestor positions?</param>
        public static void ResetChildPositions(this Transform transform, bool recursive = false)
        {
            foreach (Transform child in transform)
            {
                child.position = Vector3.zero;

                if (recursive)
                {
                    child.ResetChildPositions(recursive);
                }
            }
        }

        /// <summary>
        /// Sets the layer of the transform's children.
        /// </summary>
        /// <param name="transform">Parent transform.</param>
        /// <param name="layerName">Name of layer.</param>
        /// <param name="recursive">Also set ancestor layers?</param>
        public static void SetChildLayers(this Transform transform, string layerName, bool recursive = false)
        {
            var layer = LayerMask.NameToLayer(layerName);
            SetChildLayersHelper(transform, layer, recursive);
        }

        static void SetChildLayersHelper(Transform transform, int layer, bool recursive)
        {
            foreach (Transform child in transform)
            {
                child.gameObject.layer = layer;

                if (recursive)
                {
                    SetChildLayersHelper(child, layer, recursive);
                }
            }
        }

        /// <summary>
        /// Sets the x component of the transform's position.
        /// </summary>
        /// <param name="x">Value of x.</param>
        public static void SetX( this Transform transform, float x )
        {
            transform.position = new Vector3( x, transform.position.y, transform.position.z );
        }

        /// <summary>
        /// Sets the y component of the transform's position.
        /// </summary>
        /// <param name="y">Value of y.</param>
        public static void SetY( this Transform transform, float y )
        {
            transform.position = new Vector3( transform.position.x, y, transform.position.z );
        }

        /// <summary>
        /// Sets the z component of the transform's position.
        /// </summary>
        /// <param name="z">Value of z.</param>
        public static void SetZ( this Transform transform, float z )
        {
            transform.position = new Vector3( transform.position.x, transform.position.y, z );
        }
        
        
           public static Transform GetOrCreateTransform(this MonoBehaviour self, string name)
        {
            GameObject go = GameObject.Find(name);


            if (go == null)
                go = new GameObject(name);


            return go.transform;
        }


        //
        // transform.position

        public static Vector3 SetPosX(this Transform self, float x)
        {
            Vector3 pos = self.position;
            pos.x = x;
            self.position = pos;
            return pos;
        }

        public static Vector3 SetPosY(this Transform self, float y)
        {
            Vector3 pos = self.position;
            pos.y = y;
            self.position = pos;
            return pos;
        }

        public static Vector3 SetPosZ(this Transform self, float z)
        {
            Vector3 pos = self.position;
            pos.z = z;
            self.position = pos;
            return pos;
        }

        public static Vector3 SetPosXY(this Transform self, float x, float y)
        {
            Vector3 pos = self.position;
            pos.x = x;
            pos.y = y;
            self.position = pos;
            return pos;
        }

        public static Vector3 SetPosXYZ(this Transform self, float x, float y, float z)
        {
            Vector3 pos = self.position;
            pos.x = x;
            pos.y = y;
            pos.z = z;
            self.position = pos;
            return pos;
        }


        // transform.localScale

        public static Vector3 SetScaleX(this Transform self, float x)
        {
            Vector3 scale = self.localScale;
            scale.x = x;
            self.localScale = scale;
            return scale;
        }

        public static Vector3 SetScaleY(this Transform self, float y)
        {
            Vector3 scale = self.localScale;
            scale.y = y;
            self.localScale = scale;
            return scale;
        }

        public static Vector3 SetScaleZ(this Transform self, float z)
        {
            Vector3 scale = self.localScale;
            scale.z = z;
            self.localScale = scale;
            return scale;
        }

        public static Vector3 SetScaleXY(this Transform self, float x, float y)
        {
            Vector3 scale = self.localScale;
            scale.x = x;
            scale.y = y;
            self.localScale = scale;
            return scale;
        }

        public static Vector3 SetScaleXYZ(this Transform self, float x, float y, float z)
        {
            Vector3 scale = self.localScale;
            scale.x = x;
            scale.y = y;
            scale.z = z;
            self.localScale = scale;
            return scale;
        }

    }
}
