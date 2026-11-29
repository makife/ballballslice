using System.Collections;
using BallBallSlice.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace BallBallSlice.Tests.PlayMode
{
    public class BulletTests
    {
        [UnityTest]
        public IEnumerator Bullet_MovesUpward_AfterLaunch()
        {
            var go = new GameObject("TestBullet");
            var bullet = go.AddComponent<Bullet>();
            bullet.Launch(Vector3.up * 10f);

            var startY = go.transform.position.y;
            yield return null;

            Assert.Greater(go.transform.position.y, startY);

            Object.DestroyImmediate(go);
        }
    }
}
