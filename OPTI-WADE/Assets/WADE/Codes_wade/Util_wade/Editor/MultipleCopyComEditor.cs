using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using WADE.Codes_wade.Util_wade;

[CustomEditor(typeof(MultipleCopyComps))]
[CanEditMultipleObjects] 
public class MultipleCopyComEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        var mcc =  (MultipleCopyComps)this.target;
        if (GUILayout.Button("DO THAT", EditorStyles.miniButton))
        {
            mcc.CopyRoot();
        }
        DrawDefaultInspector ();
    }
}
