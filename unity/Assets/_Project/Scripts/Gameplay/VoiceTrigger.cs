using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// CHITRAGUPT speaks once, the first time Nachiket enters. Separate several lines with '|'.
    /// The Sanskrit (if any) is shown with the first line.
    /// </summary>
    public class VoiceTrigger : Zone
    {
        [TextArea] public string sanskrit = "";
        [TextArea] public string line = "";
        bool _done;

        protected override void OnEnter()
        {
            if (_done) return;
            _done = true;
            var lines = (line ?? "").Split('|');
            for (int i = 0; i < lines.Length; i++)
                Chitragupt.Say(lines[i].Trim(), i == 0 ? sanskrit : null);
        }
    }
}
