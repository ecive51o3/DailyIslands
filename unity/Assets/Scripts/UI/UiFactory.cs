using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DailyIsland.UI
{
    /// <summary>以程式建立 UI。座標以父物件左上角為原點，設計尺寸 1080 x 1920。</summary>
    public static class UiFactory
    {
        public static readonly Color Ink = new Color(0.13f, 0.20f, 0.27f);
        public static readonly Color Sub = new Color(0.40f, 0.47f, 0.53f);
        public static readonly Color Main = new Color(0.05f, 0.46f, 0.50f);
        public static readonly Color Pale = new Color(0.88f, 0.94f, 0.94f);
        public static readonly Color Gold = new Color(0.98f, 0.82f, 0.45f);
        public static readonly Color Page = new Color(0.96f, 0.97f, 0.97f);

        static Font font;

        static Font GetFont()
        {
            if (font == null)
                font = Font.CreateDynamicFontFromOSFont(
                    new[] { "Microsoft JhengHei", "PingFang TC", "Noto Sans CJK TC", "Arial" }, 32);
            return font;
        }

        public static RectTransform Place(GameObject go, Transform parent, float x, float y, float w, float h)
        {
            RectTransform rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        public static GameObject Group(string name, Transform parent, float x, float y, float w, float h)
        {
            var go = new GameObject(name);
            Place(go, parent, x, y, w, h);
            return go;
        }

        public static Image Panel(string name, Transform parent, float x, float y, float w, float h, Color color)
        {
            GameObject go = Group(name, parent, x, y, w, h);
            Image img = go.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static Text Label(string name, Transform parent, float x, float y, float w, float h,
            string content, int size, Color color, TextAnchor anchor)
        {
            GameObject go = Group(name, parent, x, y, w, h);
            Text t = go.AddComponent<Text>();
            t.font = GetFont();
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.text = content;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        public static Button MakeButton(string name, Transform parent, float x, float y, float w, float h,
            string content, int size, UnityAction onClick)
        {
            Image img = Panel(name, parent, x, y, w, h, Main);
            Button b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            b.onClick.AddListener(onClick);
            Label(name + "_Text", img.transform, 0, 0, w, h, content, size, Color.white, TextAnchor.MiddleCenter);
            return b;
        }

        public static void SetButton(Button b, string content, bool interactable)
        {
            b.interactable = interactable;
            b.GetComponentInChildren<Text>().text = content;
        }

        public static InputField Input(string name, Transform parent, float x, float y, float w, float h, int size)
        {
            Image img = Panel(name, parent, x, y, w, h, Color.white);
            InputField field = img.gameObject.AddComponent<InputField>();
            Text t = Label(name + "_Text", img.transform, 16, 0, w - 32, h, "", size, Ink, TextAnchor.MiddleLeft);
            t.supportRichText = false;
            field.textComponent = t;
            field.targetGraphic = img;
            return field;
        }
    }
}
