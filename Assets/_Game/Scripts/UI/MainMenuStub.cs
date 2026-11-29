using UnityEngine;
using UnityEngine.SceneManagement;

namespace BallBallSlice.UI
{
    // M1 iskeleti: gerçek ana menü ekranı M5/M6'da UITheme ile gelecek.
    public class MainMenuStub : MonoBehaviour
    {
        [SerializeField] private KeyCode playKey = KeyCode.Space;

        private void Update()
        {
            if (Input.GetKeyDown(playKey) || Input.GetMouseButtonDown(0))
            {
                SceneManager.LoadScene("Game");
            }
        }
    }
}
