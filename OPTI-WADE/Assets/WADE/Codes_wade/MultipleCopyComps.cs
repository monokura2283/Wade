using UnityEngine;

namespace WADE.Codes_wade.Util_wade
{
    public class MultipleCopyComps : MonoBehaviour
    {
        [SerializeField] private GameObject src;
        [SerializeField] private GameObject dest;


        public void CopyRoot()
        {
            CopyComponents(src,dest);
        }
        
        
        public  void CopyComponents(GameObject s, GameObject d)
        {
#if UNITY_EDITOR
            var components = s.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                UnityEditorInternal.ComponentUtility.CopyComponent(components[i]);
                UnityEditorInternal.ComponentUtility.PasteComponentAsNew(d);
            }

            for (int i = 0; i < s.transform.childCount; i++)
            {
                var sc = s.transform.GetChild(i);
                var dc = d.transform.GetChild(i);
                if (sc != null && dc != null && sc.name == dc.name)
                {
                    CopyComponents(sc.gameObject, dc.gameObject);
                }
            }     
#endif
         
        }
    }
}
