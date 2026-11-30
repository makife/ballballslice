using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BallBallSlice.UI
{
    // Ana menu <-> Karakter ekrani <-> Game arasindaki basit sahne gecisleri icin tek amacli, tekrar
    // kullanilabilir buton (gercek sahne gecis animasyonlari M8 cila fazinda eklenecek).
    public class SceneLoadButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private string sceneName;

        private void Awake()
        {
            if (button != null)
            {
                button.onClick.AddListener(() => SceneManager.LoadScene(sceneName));
            }
        }
    }
}
