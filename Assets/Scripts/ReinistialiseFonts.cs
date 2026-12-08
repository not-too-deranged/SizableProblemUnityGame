using UnityEditor;

public static class Reserialize
{
    [MenuItem("Tools/Reserialize Fonts")]
    static void Run()
    {
        AssetDatabase.ForceReserializeAssets(new[] {
            "Assets/TextMesh Pro/Fonts/LiberationSans.ttf",
            "Assets/HearthPixelFont/Hearth/Hearth.ttf"
        });
    }
}