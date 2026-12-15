using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// Ash choking a passage. While the shaft above draws hard enough, the updraft carries the ash away,
    /// a little each second. Stop heating and the clearing stops (but what is cleared stays cleared).
    /// </summary>
    public class AshDrift : MonoBehaviour
    {
        public ThermalNode shaft;
        public float clearsAbovePa = 25f;
        public float secondsToClear = 8f;
        public Collider blocker;
        public Transform pile;
        [TextArea] public string clearedLine = "";

        float _cleared;
        Vector3 _scale;
        string FlagId => gameObject.scene.name + "/ash/" + name;
        public float Cleared => _cleared;

        void Start()
        {
            if (pile) _scale = pile.localScale;
            if (Ledger.HasFlag(FlagId)) _cleared = 1f;
            Apply();
        }

        void Update()
        {
            if (_cleared >= 1f || shaft == null) return;
            if (shaft.StackPressure >= clearsAbovePa)
            {
                _cleared = Mathf.Min(1f, _cleared + Time.deltaTime / secondsToClear);
                if (_cleared >= 1f)
                {
                    Ledger.SetFlag(FlagId);
                    if (!string.IsNullOrEmpty(clearedLine)) Chitragupt.Say(clearedLine);
                    AudioDirector.Play(Sfx.Hiss, transform.position);
                }
            }
            Apply();
        }

        void Apply()
        {
            if (pile) pile.localScale = new Vector3(_scale.x, Mathf.Max(0.01f, _scale.y * (1f - _cleared)), _scale.z);
            bool done = _cleared >= 1f;
            if (blocker) blocker.enabled = !done;
            if (done && pile) pile.gameObject.SetActive(false);
        }
    }
}
