using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// The fourth boon. Two plinths at the end of the gantry: the Berth (preyas, the pleasant) and the
    /// Ledger (shreyas, the good). Walking into either light is the asking. Both endings are valid;
    /// neither is called the winning one.
    /// </summary>
    public class EndingZone : Zone
    {
        public enum Choice { Preyas, Shreyas }
        public Choice choice;
        [TextArea] public string sanskrit = "";
        [TextArea] public string lines = "";
        public string title = "";
        public string subtitle = "";
        [TextArea] public string credits = "THE LAST ASCENT\n\nA game by Nachiket\n\nthermodynamics: real  ·  the engine's cell: the one lie\nmusic: synthesized in-house, raga Bhupali over a tanpura drone\nwords of the Katha Upanishad: public domain, ancient";

        static bool _chosen;

        void OnEnable() => _chosen = false;

        protected override void OnEnter()
        {
            if (_chosen) return;
            _chosen = true;
            Ledger.SetEnding(choice.ToString());
            AudioDirector.Phrase();

            var parts = lines.Split('|');
            for (int i = 0; i < parts.Length; i++) Chitragupt.Say(parts[i].Trim(), i == 0 ? sanskrit : null);

            int scars = Ledger.ScarNotes.Count;
            Chitragupt.Say(scars == 0
                ? "Your ledger is clean. I did not think I would write that of you."
                : $"The ledger holds {scars} {(scars == 1 ? "scar" : "scars")} of your making. They go where the record goes.");

            Chitragupt.WhenQuiet(() =>
            {
                if (HUD.Instance == null) { Flow.Load(Flow.Title); return; }
                HUD.Instance.ShowTitle(title, subtitle, 9f);
                HUD.FadeOutThen(9f, () =>
                {
                    HUD.Instance.ShowCredits(credits, 14f);
                    HUD.FadeOutThen(14f, () => Flow.Load(Flow.Title));
                });
            });
        }
    }
}
