using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// The world shows its temperature, so the UI doesn't have to: frost creeps on cold surfaces,
    /// hot surfaces glow (approximate blackbody), water turns to ice.
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public class ThermalVisual : MonoBehaviour
    {
        public ThermalNode node;
        public Color baseColor = new Color(0.45f, 0.45f, 0.47f);
        public Color frostColor = new Color(0.82f, 0.9f, 1f);
        public Color iceColor = new Color(0.75f, 0.88f, 0.98f, 0.95f);
        [Tooltip("Glow starts above this temperature (K). Real steel glows dull red near 800 K; we start early so it reads.")]
        public float glowStart = 320f;
        public float glowFull = 420f;
        [Tooltip("HDRP emissive intensity at full glow.")]
        public float glowIntensity = 40f; // HDRP emissive: much more and auto-exposure collapses the room to white

        Material _mat;
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissiveId = Shader.PropertyToID("_EmissiveColor");

        void Awake()
        {
            _mat = GetComponent<Renderer>().material; // per-object instance
            if (node == null) node = GetComponentInParent<ThermalNode>();
        }

        void Update()
        {
            if (node == null || _mat == null) return;
            float t = node.temperature;

            Color c = baseColor;
            if (node.HasWater) c = Color.Lerp(baseColor, iceColor, node.iceFraction);
            else
            {
                // Frost from 278 K (5 C) down to 258 K.
                float frost = Mathf.InverseLerp(278f, 258f, t);
                c = Color.Lerp(baseColor, frostColor, frost);
            }
            _mat.SetColor(BaseColorId, c);

            float g = Mathf.InverseLerp(glowStart, glowFull, t);
            Color glow = Color.Lerp(new Color(1f, 0.25f, 0.05f), new Color(1f, 0.6f, 0.3f), g);
            _mat.SetColor(EmissiveId, glow * (g * g * glowIntensity));
        }
    }
}
