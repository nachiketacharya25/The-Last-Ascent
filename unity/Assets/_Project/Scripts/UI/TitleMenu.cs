using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FourthBoon
{
    /// <summary>Title: Begin / Continue / New Ascent / Leave. One ledger, one journey.</summary>
    public class TitleMenu : MonoBehaviour
    {
        Font _font;
        GameObject _confirm;

        void Awake()
        {
            FirstPersonController.Lock(false);
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            if (FindAnyObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var canvasGo = new GameObject("Title Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasGo.transform;

            Label(root, "THE LAST ASCENT", 86, new Vector2(0, 250), FontStyle.Normal, new Color(0.95f, 0.92f, 0.86f));
            Label(root, "Three boons were given. The fourth must be asked for.", 26, new Vector2(0, 170), FontStyle.Italic, new Color(0.8f, 0.78f, 0.72f));

            bool journey = Ledger.HasJourney && Ledger.Scene != Flow.Title;
            float y = 30f;
            if (journey)
            {
                Button(root, "Continue", new Vector2(0, y), () => Flow.Load(Ledger.Scene)); y -= 80f;
                Button(root, "New Ascent", new Vector2(0, y), AskNewAscent); y -= 80f;
            }
            else
            {
                Button(root, "Begin", new Vector2(0, y), () => { Ledger.Erase(); Flow.Load(Flow.Order[1]); }); y -= 80f;
            }
            Button(root, "Leave", new Vector2(0, y), Application.Quit);

            if (!string.IsNullOrEmpty(Ledger.Ending))
                Label(root, Ledger.Ending == "Shreyas" ? "Last time, you chose the good." : "Last time, you chose the pleasant.",
                    22, new Vector2(0, -330), FontStyle.Italic, new Color(1f, 0.86f, 0.6f, 0.8f));

            _confirm = new GameObject("Confirm", typeof(RectTransform));
            _confirm.transform.SetParent(root, false);
            Label(_confirm.transform, "Erase the ledger? Every scar and boon will be forgotten.", 26, new Vector2(0, -200), FontStyle.Italic, new Color(1f, 0.8f, 0.7f));
            Button(_confirm.transform, "Erase and begin", new Vector2(-200, -270), () => { Ledger.Erase(); Flow.Load(Flow.Order[1]); });
            Button(_confirm.transform, "Keep", new Vector2(200, -270), () => _confirm.SetActive(false));
            _confirm.SetActive(false);
        }

        void AskNewAscent() => _confirm.SetActive(true);

        Text Label(Transform parent, string text, int size, Vector2 pos, FontStyle style, Color color)
        {
            var go = new GameObject(text, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(1600, size * 1.6f);
            var t = go.GetComponent<Text>();
            t.font = _font; t.fontSize = size; t.fontStyle = style; t.color = color;
            t.alignment = TextAnchor.MiddleCenter; t.text = text; t.raycastTarget = false;
            return t;
        }

        void Button(Transform parent, string text, Vector2 pos, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(text + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(360, 60);
            var img = go.GetComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.06f);
            var b = go.GetComponent<Button>();
            var colors = b.colors;
            colors.highlightedColor = new Color(1f, 0.85f, 0.6f, 0.9f);
            colors.pressedColor = new Color(1f, 0.7f, 0.4f, 1f);
            b.colors = colors;
            b.onClick.AddListener(onClick);
            var label = Label(go.transform, text, 30, Vector2.zero, FontStyle.Normal, new Color(0.95f, 0.92f, 0.86f));
            label.rectTransform.sizeDelta = rt.sizeDelta;
        }
    }
}
