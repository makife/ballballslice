using BallBallSlice.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace BallBallSlice.UI
{
    public class UltiButtonController : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Text fillText;
        [SerializeField] private Image fillImage;

        private static readonly Color NotReadyColor = new Color(0.35f, 0.35f, 0.4f);
        private static readonly Color ReadyColor = new Color(0.95f, 0.75f, 0.15f);

        private void Start()
        {
            if (button != null)
            {
                button.onClick.AddListener(OnClicked);
            }
        }

        private void Update()
        {
            var ulti = UltimateController.Instance;
            var fraction = ulti != null ? ulti.ChargeFraction : 0f;
            var ready = ulti != null && ulti.IsReady;

            if (fillText != null)
            {
                fillText.text = ready ? "ULTI!" : Mathf.RoundToInt(fraction * 100f) + "%";
            }

            if (fillImage != null)
            {
                fillImage.color = Color.Lerp(NotReadyColor, ReadyColor, fraction);
            }

            if (button != null)
            {
                button.interactable = ready;
            }
        }

        private void OnClicked()
        {
            UltimateController.Instance?.TryActivate();
        }
    }
}
