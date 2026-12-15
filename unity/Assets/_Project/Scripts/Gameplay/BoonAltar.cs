using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// The end of a stanza. CHITRAGUPT reads back what the way up cost, grants a boon, returns one page
    /// of the ledger, and the ascent continues to the next stanza.
    /// </summary>
    public class BoonAltar : Zone
    {
        public int boonNumber = 1;
        [TextArea] public string sanskrit = "";
        [TextArea] public string translation = "";
        [TextArea] public string grantLine = "";
        [TextArea] public string page = "";
        public string stanzaEndTitle = "I  ·  HIMA";
        public string stanzaEndSubtitle = "end of the first stanza";
        public float secondsBeforeNext = 9f;
        bool _done;

        protected override void OnEnter()
        {
            if (_done) return;
            _done = true;
            if (Ledger.Boons >= boonNumber)
            {
                Chitragupt.Say("This boon is already yours. Go on.");
                Chitragupt.WhenQuiet(Flow.Next);
                return;
            }

            var scars = new System.Collections.Generic.List<string>(Ledger.ScarNotes);
            Ledger.GrantBoon(boonNumber, page);
            AudioDirector.Phrase();
            Chitragupt.Say(translation, sanskrit);
            if (scars.Count == 0) Chitragupt.Say("You leave no mark behind you. Few do.");
            else
            {
                Chitragupt.Say("Before the boon, the ledger. This is what the way up has cost:");
                foreach (var s in scars) Chitragupt.Say(s);
            }
            Chitragupt.Say(grantLine);
            Chitragupt.Say(page);
            string sub = scars.Count == 0 ? stanzaEndSubtitle : $"{stanzaEndSubtitle}  ·  {scars.Count} {(scars.Count == 1 ? "scar" : "scars")} written";
            Chitragupt.WhenQuiet(() =>
            {
                if (HUD.Instance != null) HUD.Instance.ShowTitle(stanzaEndTitle, sub, secondsBeforeNext);
                HUD.FadeOutThen(secondsBeforeNext, Flow.Next);
            });
        }
    }
}
