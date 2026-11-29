using UnityEngine;
using UnityEngine.SceneManagement;

namespace BallBallSlice.Core
{
    public class BootLoader : MonoBehaviour
    {
        [SerializeField] private string nextScene = "MainMenu";

        private void Start()
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}
