using UnityEditor;
using UnityEngine;

public static class FixModelImport
{
    [MenuItem("Tools/Reimport Dungeon Models")]
    static void Run()
    {
        var guids = AssetDatabase.FindAssets("t:Model",
            new[] { "Assets/BrokenVector/LowPolyDungeon/Models" });
        try
        {
            AssetDatabase.StartAssetEditing();
            foreach (var g in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(g);
                if (AssetImporter.GetAtPath(path) is ModelImporter mi)
                {
                    mi.SaveAndReimport();
                }
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        Debug.Log($"Reimported {guids.Length} models");
    }
}