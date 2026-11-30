using UnityEngine;
using UnityEngine.UI;

namespace BallBallSlice.UI
{
    // SceneBuilder'daki CreateUiText Editor-only derleniyor (Assets/Editor altinda); karakter ekrani
    // gibi tamamen runtime'da (item listesi verisine gore) kurulan UI parcalari icin ayni ihtiyaci
    // player build'inde de calisan bu yardimci karsiliyor.
    public static class UiFactory
    {
        public static Text CreateText(Transform parent, string text, int fontSize, TextAnchor alignment, Color color)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var uiText = go.AddComponent<Text>();
            uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            uiText.fontSize = fontSize;
            uiText.alignment = alignment;
            uiText.color = color;
            uiText.text = text;
            uiText.horizontalOverflow = HorizontalWrapMode.Wrap;
            uiText.verticalOverflow = VerticalWrapMode.Overflow;
            return uiText;
        }

        public static Button CreateButton(Transform parent, string label, Color backgroundColor, out Text labelText)
        {
            var go = new GameObject("Button");
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();

            var image = go.AddComponent<Image>();
            image.color = backgroundColor;
            var button = go.AddComponent<Button>();

            labelText = CreateText(go.transform, label, 26, TextAnchor.MiddleCenter, Color.white);
            return button;
        }

        public static RectTransform PositionRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return rect;
        }
    }
}
