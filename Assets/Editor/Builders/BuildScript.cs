using System;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace BallBallSlice.Editor.Builders
{
    // GitHub Actions'taki game-ci/unity-builder adımı bu metodu "buildMethod" olarak çağırır.
    // targetPlatform / androidAppBundle gibi workflow girdileri Unity'ye CLI argümanı olarak
    // geçtiği için EditorUserBuildSettings üzerinden burada okunabiliyor.
    public static class BuildScript
    {
        public static void Build()
        {
            ProjectSetup.EnsureRenderPipeline();
            SceneBuilder.BuildAllScenes();

            var target = EditorUserBuildSettings.activeBuildTarget;
            var options = new BuildPlayerOptions
            {
                scenes = GetScenePaths(),
                locationPathName = GetOutputPath(target),
                target = target,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"Build failed: {report.summary.result} ({report.summary.totalErrors} errors)");
            }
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
    }
}
