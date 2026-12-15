using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// A permanent consequence. When the watched node crosses the threshold, the world changes and
    /// CHITRAGUPT writes it down. On load, recorded scars are re-applied silently: no reload undoes them.
    /// </summary>
    public class ScarTrigger : MonoBehaviour
    {
        public string scarId = "scar";
        public ThermalNode node;
        [Tooltip("Scar when the node rises above this temperature (K).")]
        public float aboveKelvin = 330f;
        [TextArea] public string ledgerNote = "Something broke.";
        [TextArea] public string chitraguptLine = "";

        [Header("What changes")]
        public GameObject[] enableOnScar;
        public GameObject[] disableOnScar;
        [Tooltip("The node stops accepting the engine's heat (a burst pipe).")]
        public bool nodeStopsAcceptingHeat;
        public Sfx sound = Sfx.Crack;

        bool _applied;

        void Start()
        {
            if (Ledger.HasScar(scarId)) Apply();
        }

        void Update()
        {
            if (_applied || node == null) return;
            if (node.temperature > aboveKelvin)
            {
                Ledger.RecordScar(scarId, ledgerNote);
                Apply();
                AudioDirector.Play(sound, node.transform.position, 1f);
                if (!string.IsNullOrEmpty(chitraguptLine)) Chitragupt.Say(chitraguptLine);
            }
        }

        void Apply()
        {
            _applied = true;
            foreach (var g in enableOnScar) if (g) g.SetActive(true);
            foreach (var g in disableOnScar) if (g) g.SetActive(false);
            if (nodeStopsAcceptingHeat && node) node.acceptsHeat = false;
        }
    }
}
