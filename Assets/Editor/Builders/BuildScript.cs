using System;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace BallBallSlice.Editor.Builders
{
    // GitHub Actions'taki game-ci/unity-builder adımı bu metodu "buildMethod" olarak çağırır.
    // targetPlatform / androidAppBundle gibi workflow girdileri Unity'ye CLI argümanı olarak
    // geçtiği için EditorUserBuildSettings üzerinden burada okunabiliyor.
    //
    // ReportSummary/ExitWithResult, game-ci'nin kendi varsayılan BuildScript.cs'inin yazdığı
    // "Build results" bloğu ve "Build succeeded!" satırını bire bir taklit ediyor: game-ci CLI'ın
    // kendi build doğrulaması (validateBuild) Unity'nin gerçek sonucuna değil, bu satırları log'da
    // arayarak çalışıyor — onlar olmadan gerçek build başarılı olsa bile CLI "hata" raporluyordu.
    public static class BuildScript
    {
        private static readonly string Eol = Environment.NewLine;

        public static void Build()
        {
            ProjectSetup.EnsureRenderPipeline();
            SceneBuilder.BuildAllScenes();

            var target = EditorUserBuildSettings.activeBuildTarget;
            if (target == BuildTarget.WebGL)
            {
                // GitHub Pages statik barindirma oldugu icin "Content-Encoding: gzip" header'ini
                // gonderemiyor; decompressionFallback acilinca tarayici sikistirmayi kendi JS'iyle
                // aciyor, sunucu ayarina gerek kalmiyor.
                PlayerSettings.WebGL.decompressionFallback = true;
                // Unity 6000.0.35f1-41f1 arasinda dataCaching + decompressionFallback birlikte
                // acikken loader.js'in cacheControl fonksiyonu "Cannot read properties of
                // undefined (reading 'match')" ile cakiliyor (duzeltme: 6000.0.42f1). dataCaching
                // sadece tarayicinin kendi IndexedDB cache'ini kapatiyor, yukleme calismasi icin
                // gerekli degil.
                PlayerSettings.WebGL.dataCaching = false;
            }

            var options = new BuildPlayerOptions
            {
                scenes = GetScenePaths(),
                locationPathName = GetOutputPath(target),
                target = target,
                options = BuildOptions.None
            };

            var summary = BuildPipeline.BuildPlayer(options).summary;
            ReportSummary(summary);
            ExitWithResult(summary.result);
        }

        private static string[] GetScenePaths()
        {
            var scenes = EditorBuildSettings.scenes;
            var paths = new string[scenes.Length];
            for (var i = 0; i < scenes.Length; i++)
            {
                paths[i] = scenes[i].path;
            }

            return paths;
        }

        private static string GetOutputPath(BuildTarget target)
        {
            switch (target)
            {
                case BuildTarget.WebGL:
                    return "Builds/WebGL";
                case BuildTarget.Android:
                    return EditorUserBuildSettings.buildAppBundle
                        ? "Builds/Android/BallBallSlice.aab"
                        : "Builds/Android/BallBallSlice.apk";
                default:
                    return "Builds/" + target;
            }
        }

        private static void ReportSummary(BuildSummary summary)
        {
            Console.WriteLine(
                $"{Eol}" +
                $"###########################{Eol}" +
                $"#      Build results      #{Eol}" +
                $"###########################{Eol}" +
                $"{Eol}" +
                $"Duration: {summary.totalTime}{Eol}" +
                $"Warnings: {summary.totalWarnings}{Eol}" +
                $"Errors: {summary.totalErrors}{Eol}" +
                $"Size: {summary.totalSize} bytes{Eol}" +
                $"{Eol}"
            );
        }

        private static void ExitWithResult(BuildResult result)
        {
            switch (result)
            {
                case BuildResult.Succeeded:
                    Console.WriteLine("Build succeeded!");
                    EditorApplication.Exit(0);
                    break;
                case BuildResult.Failed:
                    Console.WriteLine("Build failed!");
                    EditorApplication.Exit(101);
                    break;
                case BuildResult.Cancelled:
                    Console.WriteLine("Build cancelled!");
                    EditorApplication.Exit(102);
                    break;
                default:
                    Console.WriteLine("Build result is unknown!");
                    EditorApplication.Exit(103);
                    break;
            }
        }
    }
}
