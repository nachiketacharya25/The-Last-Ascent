using UnityEngine;
using UnityEngine.InputSystem;

namespace FourthBoon
{
    /// <summary>
    /// Maxwell's demon in your hand. Hold Q (or left mouse) to draw heat out of what you aim at; hold E
    /// (or right mouse) to push stored heat into what you aim at (aim at nothing: the air around you).
    /// From the iron halls on, hold R to RESTORE rust to iron. That act, choosing the sink, is the whole game.
    ///
    /// Real physics: moving heat Q out of something cold (Tc) and rejecting it warm (Th) needs at least
    /// W = Q (Th/Tc - 1) of work (Carnot), and the device must reject Q + W. Lifting heat above Th costs
    /// work too. Landauer says the demon's erased memory is where that cost hides. The ONE lie: the
    /// engine's cell supplies the work and the store holds hundreds of megajoules in your hand.
    /// When the store is full it vents into the air you breathe.
    /// </summary>
    public class DemonEngine : MonoBehaviour
    {
        public Camera aimCamera;
        public float range = 14f;
        [Tooltip("Watts of heat drawn from the target (the one lie).")]
        public float drawPower = 15e6f;
        [Tooltip("Watts of heat pushed into the target.")]
        public float pushPower = 20e6f;
        [Tooltip("Watts of chemical energy put into reducing rust.")]
        public float restorePower = 6e6f;
        [Tooltip("Joules the engine can hold before it must vent.")]
        public float storeCapacity = 150e6f;
        [Tooltip("Temperature the engine rejects heat at (K). Sets the Carnot cost.")]
        public float rejectTemperature = 330f;
        public Renderer coreRenderer;

        public double Stored { get; private set; }
        public float StoreFraction => (float)(Stored / storeCapacity);
        public ThermalNode Target { get; private set; }
        public RustNode RustTarget { get; private set; }
        public string Mode { get; private set; } = "";
        public static bool CanRestore => Ledger.Boons >= 1;

        readonly RaycastHit[] _hits = new RaycastHit[16];
        static readonly System.Collections.Generic.IComparer<RaycastHit> HitDistance = Comparer.Instance;
        sealed class Comparer : System.Collections.Generic.IComparer<RaycastHit>
        {
            public static readonly Comparer Instance = new Comparer();
            public int Compare(RaycastHit x, RaycastHit y) => x.distance.CompareTo(y.distance);
        }

        Material _coreMat;
        AudioSource _hum;
        bool _ventWarned, _stoneWarned, _nearlyFullWarned;
        static readonly int EmissiveId = Shader.PropertyToID("_EmissiveColor");

        void Awake()
        {
            if (aimCamera == null) aimCamera = GetComponentInChildren<Camera>();
            if (coreRenderer) _coreMat = coreRenderer.material;
            _hum = gameObject.AddComponent<AudioSource>();
            _hum.loop = true;
            _hum.volume = 0f;
            _hum.spatialBlend = 0f;
        }

        void Start()
        {
            var clip = AudioDirector.Get(Sfx.Hum);
            if (clip != null) { _hum.clip = clip; _hum.Play(); }
        }

        void Update()
        {
            Aim();
            Mode = "";
            var mouse = Mouse.current;
            var kb = Keyboard.current;
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            float dt = Time.deltaTime;

            if (kb != null && kb.rKey.isPressed && CanRestore)
            {
                if (RustTarget != null) Restore(RustTarget, dt);
                else Mode = "nothing here has rusted";
            }
            else
            {
                // Aiming at nothing in particular means the air around you.
                // Keyboard first (Q draw, E release) so a trackpad never has to hold a click; mouse buttons still work.
                var subject = Target != null ? Target : AirHere();
                bool draw = kb != null && kb.qKey.isPressed || locked && mouse != null && mouse.leftButton.isPressed;
                bool push = kb != null && kb.eKey.isPressed || locked && mouse != null && mouse.rightButton.isPressed;
                if (subject != null)
                {
                    if (draw) Draw(subject, dt);
                    else if (push) Push(subject, dt);
                }
            }

            if (!_nearlyFullWarned && StoreFraction > 0.8f)
            {
                _nearlyFullWarned = true;
                Chitragupt.Say("The engine is nearly full. Give the warmth somewhere to live, or it will choose for you.");
            }
            if (Stored > storeCapacity) Vent(Stored - storeCapacity);
            UpdateCore();
            UpdateHum();
        }

        void Aim()
        {
            Target = null;
            RustTarget = null;
            if (aimCamera == null) return;
            // Triggers count (liquid water is aimable but not walkable); room/voice zones do not.
            var ray = new Ray(aimCamera.transform.position, aimCamera.transform.forward);
            int n = Physics.RaycastNonAlloc(ray, _hits, range, ~0, QueryTriggerInteraction.Collide);
            System.Array.Sort(_hits, 0, n, HitDistance);
            for (int i = 0; i < n; i++)
            {
                var c = _hits[i].collider;
                if (c.GetComponent<Zone>() != null || c.GetComponentInParent<FirstPersonController>() != null) continue;
                Target = c.GetComponentInParent<ThermalNode>();
                RustTarget = c.GetComponentInParent<RustNode>();
                return; // the first solid thing you see
            }
        }

        /// <summary>Draw heat out of n for dt seconds (public so tests can drive the engine).</summary>
        public void Draw(ThermalNode n, float dt)
        {
            if (n.temperature <= n.minDrawTemperature) { Mode = "cannot draw: too cold"; return; }
            double q = drawPower * dt;
            double tc = n.temperature;
            double w = tc < rejectTemperature ? q * (rejectTemperature / tc - 1.0) : 0.0;
            n.AddHeat(-q);
            Stored += q + w;
            Mode = "drawing";
        }

        /// <summary>Push stored heat into n for dt seconds.</summary>
        public void Push(ThermalNode n, float dt)
        {
            if (!n.acceptsHeat) { Mode = "it takes no more"; return; }
            double q = System.Math.Min(pushPower * dt, Stored);
            q = System.Math.Min(q, n.Headroom());
            if (q <= 0)
            {
                Mode = Stored <= 0 ? "empty" : "saturated: wait";
                if (Stored > 0 && n.maxAcceptTemperature > 0f && !_stoneWarned)
                {
                    _stoneWarned = true;
                    Chitragupt.Say("The stone is full. Wait. It is drinking the warmth down into the mountain.");
                }
                return;
            }
            // Second law: lifting heat above the engine's own temperature costs work too, and that work
            // arrives as extra heat in the target. (The cell supplies it; that is still the one lie.)
            double delivered = n.temperature > rejectTemperature ? q * (n.temperature / rejectTemperature) : q;
            n.AddHeat(delivered);
            Stored -= q;
            Mode = "releasing";
        }

        /// <summary>Reduce rust back to iron. The bonds store most of it; the cell's losses become heat in the store.</summary>
        public void Restore(RustNode r, float dt)
        {
            if (r.IsRestored) { Mode = "already iron"; return; }
            double used = r.Restore(restorePower * dt);
            Stored += used * (1.0 / RustNode.CellEfficiency - 1.0);
            Mode = "restoring";
        }

        ThermalNode AirHere()
        {
            var room = RoomZone.At(transform.position + Vector3.up);
            return room != null ? room.air : null;
        }

        /// <summary>For saving: put back what the engine held.</summary>
        public void RestoreStored(double joules) => Stored = System.Math.Max(0, joules);

        /// <summary>Overflow goes where you stand. That is the price of not choosing.</summary>
        void Vent(double joules)
        {
            var air = AirHere();
            if (air != null) air.AddHeat(joules);
            Stored -= joules;
            if (!_ventWarned)
            {
                _ventWarned = true;
                Chitragupt.Say("The engine was full. It breathed out into your air.");
            }
        }

        void UpdateCore()
        {
            if (_coreMat == null) return;
            float f = Mathf.Clamp01(StoreFraction);
            Color c = Color.Lerp(new Color(0.3f, 0.5f, 1f), new Color(1f, 0.35f, 0.08f), f);
            _coreMat.SetColor(EmissiveId, c * Mathf.Lerp(4f, 28f, f * f));
        }

        void UpdateHum()
        {
            if (_hum == null) return;
            bool working = Mode == "drawing" || Mode == "releasing" || Mode == "restoring";
            float target = 0.04f + (working ? 0.18f : 0f) + 0.1f * Mathf.Clamp01(StoreFraction);
            _hum.volume = Mathf.MoveTowards(_hum.volume, target, Time.deltaTime * 0.6f);
            float pitch = Mode == "drawing" ? 0.85f : Mode == "releasing" ? 1.25f : Mode == "restoring" ? 1.6f : 1f;
            _hum.pitch = Mathf.MoveTowards(_hum.pitch, pitch + 0.3f * StoreFraction, Time.deltaTime * 1.5f);
        }
    }
}
