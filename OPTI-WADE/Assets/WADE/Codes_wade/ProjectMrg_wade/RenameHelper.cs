using UnityEditor;
using UnityEngine;

namespace WADE.Codes.ProjectMrg_wade
{
    public class RenameHelper : MonoBehaviour
    {
        [MenuItem(@"Selection/Test")]
        public static void ChangeFile()
        {
            UnityEngine.Object[] m_objects = UnityEditor.Selection.objects;//选择资源对象  
            int index = 0;//序号  
            for (int i = 0; i < m_objects.Length; i++)
            {
                {
                    string path = UnityEditor.AssetDatabase.GetAssetPath(m_objects[i]);
                    if (!m_objects[i].name.EndsWith("_wade"))
                    {
                        string newName = m_objects[i].name + "_wade";
                        UnityEditor.AssetDatabase.RenameAsset(path, newName); 
                    }
                    index++;
                }
            }
            UnityEditor.AssetDatabase.SaveAssets();
            UnityEditor.AssetDatabase.Refresh();
        }
    }
}
