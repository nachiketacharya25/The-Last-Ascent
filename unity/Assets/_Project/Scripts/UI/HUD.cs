using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FourthBoon
{
    /// <summary>
    /// Almost no UI, by design: a reticle, CHITRAGUPT's subtitles, stanza titles, and the ledger (hold Tab).
    /// F1 toggles a developer readout of the thermodynamics for tuning chambers.
    /// </summary>
    public class HUD : MonoBehaviour
    {
        public static HUD Instance { get; private set; }
        public static bool LedgerOpen { get; private set; }

        public DemonEngine engine;
        public Breath breath;
        public string openingTitle = "I  ·  HIMA";
        public string openingSubtitle = "frost";

        Text _sanskrit, _english, _title, _subtitle, _debug, _ledger, _controls, _reticle;
        CanvasGroup _titleGroup;
        float _titleTime, _titleDuration, _controlsTime;
        bool _debugOn;
        Font _font;

        void Awake()
        {
            Instance = this;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var canvasGo = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasGo.transform;

            _reticle = MakeText(root, "Reticle", "·", 34, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(40, 40));
            _sanskrit = MakeText(root, "Sanskrit", "", 30, TextAnchor.LowerCenter, new Vector2(0.5f, 0f), new Vector2(0, 170), new Vector2(1500, 90));
            _sanskrit.fontStyle = FontStyle.Italic;
            _sanskrit.color = new Color(1f, 0.86f, 0.6f);
            _english = MakeText(root, "English", "", 30, TextAnchor.UpperCenter, new Vector2(0.5f, 0f), new Vector2(0, 110), new Vector2(1500, 120));

            var titleGo = new GameObject("Title", typeof(RectTransform), typeof(CanvasGroup));
            titleGo.transform.SetParent(root, false);
            _titleGroup = titleGo.GetComponent<CanvasGroup>();
            _titleGroup.alpha = 0f;
            _title = MakeText(titleGo.transform, "TitleText", "", 64, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, 60), new Vector2(1400, 120));
            _subtitle = MakeText(titleGo.transform, "Subtitle", "", 28, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(1400, 60));
            _subtitle.fontStyle = FontStyle.Italic;

            _controls = MakeText(root, "Controls", "WASD walk  ·  swipe or ARROWS look  ·  tap to focus\nQ hold — draw warmth out  ·  E hold — release it into what you aim at (nothing: your own air)\nSPACE climb  ·  TAB ledger  ·  ESC release cursor  ·  F1 instruments",
                20, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(40, -40), new Vector2(1100, 120));
            _controls.color = new Color(1f, 1f, 1f, 0.55f);

            _debug = MakeText(root, "Debug", "", 20, TextAnchor.UpperRight, new Vector2(1f, 1f), new Vector2(-40, -40), new Vector2(700, 400));
            _debug.color = new Color(0.7f, 1f, 0.8f);
            _ledger = MakeText(root, "Ledger", "", 24, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1300, 800));
            _ledger.color = new Color(1f, 0.92f, 0.78f);

            // Black veil for fades between stanzas. Drawn last, so it covers everything.
            var veilGo = new GameObject("Veil", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            veilGo.transform.SetParent(root, false);
            var vrt = veilGo.GetComponent<RectTransform>();
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one; vrt.offsetMin = vrt.offsetMax = Vector2.zero;
            veilGo.GetComponent<Image>().color = Color.black;
            veilGo.GetComponent<Image>().raycastTarget = false;
            _veil = veilGo.GetComponent<CanvasGroup>();
            _veil.alpha = 1f;
            _veilTarget = 0f;

            // Credits sit above the veil, so they read on black.
            _credits = MakeText(root, "Credits", "", 30, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400, 900));
            _credits.color = new Color(1f, 0.92f, 0.8f, 0f);
        }

        Text _credits;
        float _creditsTime, _creditsDuration;

        public void ShowCredits(string text, float seconds)
        {
            _credits.text = text;
            _creditsTime = 0f;
            _creditsDuration = seconds;
        }

        CanvasGroup _veil;
        float _veilTarget, _veilSeconds = 3f, _veilDelay;
        System.Action _afterVeil;

        /// <summary>Wait `delay` seconds, fade to black, then run the action (used to leave a stanza).</summary>
        public static void FadeOutThen(float delay, System.Action action)
        {
            if (Instance == null) { action?.Invoke(); return; }
            Instance._veilDelay = delay;
            Instance._veilTarget = 1f;
            Instance._afterVeil = action;
        }

        void Start()
        {
            if (!string.IsNullOrEmpty(openingTitle)) ShowTitle(openingTitle, openingSubtitle, 6f);
            if (DemonEngine.CanRestore)
                _controls.text += "\nR hold — restore rust to iron (the cell's losses become heat you must place)";
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        public void ShowTitle(string title, string subtitle, float seconds)
        {
            _title.text = title;
            _subtitle.text = subtitle;
            _titleTime = 0f;
            _titleDuration = seconds;
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.f1Key.wasPressedThisFrame) _debugOn = !_debugOn;
            LedgerOpen = kb != null && kb.tabKey.isPressed;

            // Subtitles
            float a = Chitragupt.Alpha;
            _english.text = Chitragupt.CurrentEnglish ?? "";
            _sanskrit.text = Chitragupt.CurrentSanskrit ?? "";
            SetAlpha(_english, a);
            SetAlpha(_sanskrit, a);

            // Title card fades in, holds, fades out.
            if (_titleDuration > 0f)
            {
                _titleTime += Time.deltaTime;
                float t = _titleTime / _titleDuration;
                _titleGroup.alpha = Mathf.Clamp01(Mathf.Min(t * 4f, (1f - t) * 4f));
                if (t >= 1f) _titleDuration = 0f;
            }

            _controlsTime += Time.deltaTime;
            SetAlpha(_controls, Mathf.Clamp01((40f - _controlsTime) / 5f) * 0.55f);

            if (_creditsDuration > 0f)
            {
                _creditsTime += Time.deltaTime;
                float ct = _creditsTime / _creditsDuration;
                SetAlpha(_credits, Mathf.Clamp01(Mathf.Min(ct * 5f, (1f - ct) * 5f)));
            }

            // Veil: fade in at the start of a stanza, out when leaving.
            if (_veilDelay > 0f) _veilDelay -= Time.deltaTime;
            else if (_veil != null)
            {
                _veil.alpha = Mathf.MoveTowards(_veil.alpha, _veilTarget, Time.deltaTime / _veilSeconds);
                if (_veilTarget >= 1f && _veil.alpha >= 1f && _afterVeil != null)
                {
                    var then = _afterVeil;
                    _afterVeil = null;
                    then();
                }
            }

            _ledger.text = LedgerOpen ? LedgerText() : "";
            _reticle.enabled = !LedgerOpen;
            _debug.text = _debugOn ? DebugText() : "";
        }

        static string LedgerText()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("THE LEDGER\n");
            sb.AppendLine($"Boons granted: {Ledger.Boons}\n");
            if (Ledger.Pages.Count > 0)
            {
                sb.AppendLine("Pages returned:");
                foreach (var p in Ledger.Pages) sb.AppendLine("  " + p);
                sb.AppendLine();
            }
            sb.AppendLine(Ledger.ScarNotes.Count == 0 ? "No scars are written. Yet." : "What you have changed:");
            foreach (var s in Ledger.ScarNotes) sb.AppendLine("  · " + s);
            return sb.ToString();
        }

        string DebugText()
        {
            var sb = new System.Text.StringBuilder();
            if (engine != null)
            {
                sb.AppendLine($"engine store  {engine.Stored / 1e6:0.0} / {engine.storeCapacity / 1e6:0} MJ  {engine.Mode}");
                var t = engine.Target;
                if (t != null)
                {
                    sb.AppendLine($"aim  {t.displayName}  {t.Celsius:0.0} C");
                    if (t.HasWater) sb.AppendLine($"     ice {t.iceFraction * 100f:0}%  ({t.waterMassKg:0} kg water)");
                    if (t.maxAcceptTemperature > 0f) sb.AppendLine($"     accepts up to {t.maxAcceptTemperature - ThermalNode.FreezingPoint:0} C");
                    if (!t.acceptsHeat) sb.AppendLine("     broken: accepts nothing");
                    if (t.stackReference != null) sb.AppendLine($"     draught {t.StackPressure:0.0} Pa over {t.stackHeight:0} m");
                }
                var r = engine.RustTarget;
                if (r != null) sb.AppendLine($"rust  {r.displayName}  {r.rustKg:0} kg  restored {r.restored * 100f:0}%  ({r.ChemicalRemaining / 1e6:0} MJ to go)");
            }
            if (breath != null && breath.CurrentRoom != null && breath.CurrentRoom.air != null)
                sb.AppendLine($"air  {breath.CurrentRoom.roomName}  {breath.CurrentRoom.air.Celsius:0.0} C  stress {breath.Stress * 100f:0}%");
            sb.AppendLine($"world energy  {ThermalNetwork.TotalEnergy() / 1e9:0.000000} GJ");
            return sb.ToString();
        }

        static void SetAlpha(Text t, float a)
        {
            var c = t.color;
            c.a = a;
            t.color = c;
        }

        Text MakeText(Transform parent, string name, string text, int size, TextAnchor align, Vector2 anchor, Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            var t = go.GetComponent<Text>();
            t.font = _font;
            t.fontSize = size;
            t.alignment = align;
            t.text = text;
            t.color = Color.white;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }
    }
}
