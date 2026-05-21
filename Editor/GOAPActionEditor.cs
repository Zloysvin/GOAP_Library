using UnityEngine;
using UnityEditor;

namespace GOAP
{
    /// <summary>
    /// Editor utilities for GOAP actions.
    /// Provides custom menu items for creating action ScriptableObject assets.
    /// </summary>
    public static class GOAPActionEditor
    {
        [MenuItem("Assets/Create/GOAP/Actions/Default Action")]
        public static void CreateDefaultAction()
        {
            var actionData = ScriptableObject.CreateInstance<GOAPDefaultActionData>();
                        
                        var path = EditorUtility.SaveFilePanelInProject(
                "Save GOAP Action",
                "NewGOAPAction",
                "asset",
                "Please enter a file name to save the GOAP action to");

            if (string.IsNullOrEmpty(path))
                return;

            AssetDatabase.CreateAsset(actionData, path);
            AssetDatabase.SaveAssets();
            
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = actionData;
        }
    }
}
