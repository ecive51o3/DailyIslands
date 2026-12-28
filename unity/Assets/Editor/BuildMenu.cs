using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildMenu
{
    const string ScenePath = "Assets/Scenes/Main.unity";

    [MenuItem("點點島/建立 Windows 執行檔")]
    public static void BuildWindows()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Directory.CreateDirectory("Assets/Scenes");
        if (!File.Exists(ScenePath))
            EditorSceneManager.SaveScene(EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects), ScenePath);

        PlayerSettings.productName = "DailyIsland";
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 540;
        PlayerSettings.defaultScreenHeight = 960;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;

        BuildPipeline.BuildPlayer(new[] { ScenePath }, "Builds/Windows/DailyIsland.exe",
            BuildTarget.StandaloneWindows64, BuildOptions.ShowBuiltPlayer);
    }
}
