using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace FourthBoon
{
    /// <summary>
    /// The air you breathe is a heat sink too. Hot air narrows your sight and slows your step;
    /// cooler air restores you. It never kills: walk somewhere cooler and wait.
    /// Thresholds: 35 C uncomfortable, 50 C+ severe (real heat-stress territory at high humidity);
    /// below 5 C the cold bites, severe by -10 C.
    /// </summary>
    public class Breath : MonoBehaviour
    {
        public float comfortableK = 308f;
        public float severeK = 323f;
        public float slowestMultiplier = 0.45f;
        public float coldComfortK = 278f;
        public float coldSevereK = 263f;
        static readonly Color HotTint = new Color(0.35f, 0.08f, 0.02f);
        static readonly Color ColdTint = new Color(0.05f, 0.12f, 0.3f);

        FirstPersonController _fpc;
        Vignette _vignette;
        DepthOfField _dof;
        float _stress;

        public float Stress => _stress;
        public RoomZone CurrentRoom { get; private set; }

        void Awake()
        {
            _fpc = GetComponent<FirstPersonController>();

            var go = new GameObject("Breath Volume");
            go.transform.SetParent(transform, false);
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 100f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            _vignette = profile.Add<Vignette>(true);
            _vignette.color.Override(new Color(0.35f, 0.08f, 0.02f));
            _vignette.intensity.Override(0f);
            _vignette.smoothness.Override(0.8f);
            // Heat haze: the far world swims out of focus as your air heats.
            _dof = profile.Add<DepthOfField>(false);
            _dof.focusMode.Override(DepthOfFieldMode.Manual);
            _dof.nearFocusStart.Override(0f);
            _dof.nearFocusEnd.Override(0f);
            _dof.farFocusStart.Override(200f);
            _dof.farFocusEnd.Override(400f);
            vol.sharedProfile = profile;
        }

        void Update()
        {
            CurrentRoom = RoomZone.At(transform.position + Vector3.up);
            float t = CurrentRoom != null && CurrentRoom.air != null ? CurrentRoom.air.temperature : 283f;
            // Heat stress above 35 C; cold stress below 5 C (severe by -10 C). Draining your own air has a price too.
            float hot = Mathf.InverseLerp(comfortableK, severeK, t);
            float cold = Mathf.InverseLerp(coldComfortK, coldSevereK, t);
            float target = Mathf.Max(hot, cold);
            if (_vignette != null && target > 0.01f) _vignette.color.value = hot >= cold ? HotTint : ColdTint;
            // Recovery is slower than onset: the body remembers.
            _stress = Mathf.MoveTowards(_stress, target, Time.deltaTime * (target > _stress ? 0.5f : 0.15f));

            if (_fpc) _fpc.speedMultiplier = Mathf.Lerp(1f, slowestMultiplier, _stress);
            if (_vignette != null) _vignette.intensity.value = Mathf.Lerp(0f, 0.6f, _stress);
            if (_dof != null)
            {
                _dof.active = _stress > 0.02f;
                _dof.farFocusStart.value = Mathf.Lerp(40f, 1.5f, _stress);
                _dof.farFocusEnd.value = Mathf.Lerp(80f, 6f, _stress);
            }
        }
    }
}
