using System.Collections.Generic;
using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// Rust is iron that gave itself to the air. Reducing it back (Fe2O3 -> 2 Fe + 3/2 O2) stores
    /// 824 kJ per mole of rust = 5.16 MJ per kg, in chemical bonds. An electrochemical cell does it at ~60%
    /// efficiency, so for every joule that goes into the iron, 0.67 J of waste heat must go somewhere.
    /// </summary>
    public class RustNode : MonoBehaviour
    {
        public const float ReductionEnthalpy = 5.161e6f;  // J per kg Fe2O3 (824.2 kJ/mol / 0.15969 kg/mol)
        public const float CellEfficiency = 0.6f;

        public static readonly List<RustNode> All = new List<RustNode>();

        public string displayName = "Rust";
        [Tooltip("kg of iron oxide to reduce.")]
        public float rustKg = 20f;
        [Range(0f, 1f)] public float restored;
        public Renderer[] renderers;
        public Color rustColor = new Color(0.42f, 0.19f, 0.07f);
        public Color ironColor = new Color(0.5f, 0.51f, 0.53f);
        [TextArea] public string restoredLine = "";

        public bool IsRestored => restored >= 0.97f;
        public double ChemicalRemaining => (1.0 - restored) * rustKg * ReductionEnthalpy;

        bool _announced;
        readonly List<Material> _mats = new List<Material>();
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int MetallicId = Shader.PropertyToID("_Metallic");

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        void Awake()
        {
            if (renderers == null || renderers.Length == 0) renderers = GetComponentsInChildren<Renderer>();
            foreach (var r in renderers) if (r) _mats.Add(r.material);
        }

        /// <summary>Put chemical energy into the oxide. Returns the joules actually used.</summary>
        public double Restore(double chemicalJoules)
        {
            double used = System.Math.Min(chemicalJoules, ChemicalRemaining);
            if (used <= 0) return 0;
            restored = Mathf.Clamp01((float)(restored + used / (rustKg * (double)ReductionEnthalpy)));
            return used;
        }

        void Update()
        {
            foreach (var m in _mats)
            {
                m.SetColor(BaseColorId, Color.Lerp(rustColor, ironColor, restored));
                m.SetFloat(MetallicId, Mathf.Lerp(0f, 0.9f, restored));
            }
            if (IsRestored && !_announced)
            {
                _announced = true;
                if (!string.IsNullOrEmpty(restoredLine)) Chitragupt.Say(restoredLine);
                AudioDirector.Play(Sfx.Clank, transform.position);
            }
        }
    }
}
