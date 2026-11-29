using BallBallSlice.Editor.Builders;
using NUnit.Framework;
using UnityEditor;

namespace BallBallSlice.Tests.EditMode
{
    public class SceneBuilderTests
    {
        [Test]
        public void BuildAllScenes_RegistersThreeScenesInBuildSettings()
        {
            SceneBuilder.BuildAllScenes();

            Assert.AreEqual(3, EditorBuildSettings.scenes.Length);
        }

        [Test]
        public void BuildAllScenes_IsIdempotent()
        {
            SceneBuilder.BuildAllScenes();
            var first = EditorBuildSettings.scenes.Length;

            SceneBuilder.BuildAllScenes();
            var second = EditorBuildSettings.scenes.Length;

            Assert.AreEqual(first, second);
        }
    }
}
