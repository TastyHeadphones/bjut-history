using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class Publish
{
    [MenuItem("Pingleyuan/Configure Web")]
    public static void Configure()
    {
        PlayerSettings.companyName = "TastyHeadphones";
        PlayerSettings.productName = "Pingleyuan 1960";
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.WebGL, "com.tastyheadphones.pingleyuan");
        PlayerSettings.defaultWebScreenWidth = 1440;
        PlayerSettings.defaultWebScreenHeight = 900;
        PlayerSettings.WebGL.template = "PROJECT:Autumn";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = false;
        PlayerSettings.WebGL.initialMemorySize = 128;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        EditorUserBuildSettings.webGLBuildSubtarget = WebGLTextureSubtarget.DXT;
        PlayerSettings.colorSpace = ColorSpace.Gamma;
        PlayerSettings.runInBackground = false;
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Pingleyuan/Publish Web")]
    public static void Web()
    {
        Configure();
        var report = BuildPipeline.BuildPlayer(new[] {"Assets/Scenes/Pingleyuan.unity"},
            "Web", BuildTarget.WebGL, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Web build failed. See Editor.log");
    }
}
