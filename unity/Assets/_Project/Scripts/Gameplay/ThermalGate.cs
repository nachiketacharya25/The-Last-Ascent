using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// A door that opens when every condition set on it is met: seals frozen, a flange hot enough to have
    /// expanded free, rust restored to iron, or a shaft drawing hard enough to lift a draught door.
    /// It latches open and the ledger remembers, so progress is never taken back.
    /// </summary>
    public class ThermalGate : MonoBehaviour
    {
        [Header("Conditions (all that are set must hold)")]
        public ThermalNode[] mustBeFrozen;
        public ThermalNode[] mustBeHot;
        [Tooltip("Steel expands ~12 um per metre per kelvin; a seized flange frees ~170 K above ambient.")]
        public float hotKelvin = 450f;
        public RustNode[] mustBeRestored;
        public ThermalNode draughtShaft;
        [Tooltip("Pascals of stack pressure needed to lift the draught door.")]
        public float draughtPa = 0f;

        [Header("Door")]
        public Transform door;
        public Vector3 openOffset = new Vector3(0f, 3.2f, 0f);
        public float openSeconds = 4f;
        [TextArea] public string openLine = "";

        Vector3 _closed;
        float _t;
        bool _open;

        string FlagId => gameObject.scene.name + "/gate/" + name;

        void Start()
        {
            if (door) _closed = door.localPosition;
            if (Ledger.HasFlag(FlagId)) { _open = true; _t = 1f; if (door) door.localPosition = _closed + openOffset; }
        }

        void Update()
        {
            if (!_open && AllMet())
            {
                _open = true;
                Ledger.SetFlag(FlagId);
                if (!string.IsNullOrEmpty(openLine)) Chitragupt.Say(openLine);
                if (door) AudioDirector.Play(Sfx.Door, door.position);
            }
            if (_open && door && _t < 1f)
            {
                _t = Mathf.Min(1f, _t + Time.deltaTime / openSeconds);
                door.localPosition = _closed + openOffset * Mathf.SmoothStep(0f, 1f, _t);
            }
        }

        public bool AllMet()
        {
            int conditions = 0;
            if (mustBeFrozen != null)
                foreach (var n in mustBeFrozen) { conditions++; if (n == null || !n.IsFrozen) return false; }
            if (mustBeHot != null)
                foreach (var n in mustBeHot) { conditions++; if (n == null || n.temperature < hotKelvin) return false; }
            if (mustBeRestored != null)
                foreach (var r in mustBeRestored) { conditions++; if (r == null || !r.IsRestored) return false; }
            if (draughtShaft != null && draughtPa > 0f)
            {
                conditions++;
                if (draughtShaft.StackPressure < draughtPa) return false;
            }
            return conditions > 0;
        }
    }
}
