using UnityEditor;
using UnityEditor.Build;

public static class Builds
{
    static readonly string[] Scenes = { "Assets/Scenes/Game.unity" };

    [MenuItem("Flip Strike/Build WebGL")]
    public static void WebGL()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        Build("Builds/WebGL", BuildTarget.WebGL);
    }

    [MenuItem("Flip Strike/Build Android APK")]
    public static void Android()
    {
        Build("Builds/FlipStrike.apk", BuildTarget.Android);
    }

    static void Build(string path, BuildTarget target)
    {
        var report = BuildPipeline.BuildPlayer(Scenes, path, target, BuildOptions.None);
        if (report.summary.totalErrors > 0) throw new BuildFailedException("Build failed: " + path);
    }
}
