using System.Collections.Generic;
using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// The music is adaptive, not a playlist. Silence and wind carry the chambers; the tanpura drone
    /// breathes underneath; wind swells with heat stress; the bansuri speaks only at mythic beats (a boon,
    /// the surface, the choice). Everything is synthesized at load (see Synth).
    /// </summary>
    public class AudioDirector : MonoBehaviour
    {
        public static AudioDirector Instance { get; private set; }

        [Tooltip("Sa of the drone, Hz. C#3 = 138.6.")]
        public float sa = 138.59f;
        public float droneVolume = 0.16f;
        public float windVolume = 0.10f;
        public float windStressBoost = 0.35f;

        AudioSource _drone, _wind, _phrase;
        readonly Dictionary<Sfx, AudioClip> _sfx = new Dictionary<Sfx, AudioClip>();
        float _fadeIn;

        // Bhupali: S R G P D  (0 2 4 7 9). A short aroha-avaroha phrase that comes to rest on Sa.
        static readonly int[] PhraseNotes = { 0, 2, 4, 7, 9, 12, 9, 7, 4, 2, 4, 0 };
        static readonly float[] PhraseBeats = { 1, 1, 1.5f, 1, 1, 2.5f, 1, 1, 1, 1, 1.5f, 3.5f };

        void Awake()
        {
            Instance = this;
            _drone = Source("Drone", Synth.Clip("tanpura", Synth.Tanpura(sa)), true);
            _wind = Source("Wind", Synth.Clip("wind", Synth.Wind()), true);
            _phrase = Source("Bansuri", Synth.Clip("bansuri", Synth.Bansuri(sa, PhraseNotes, PhraseBeats)), false);
            foreach (Sfx s in System.Enum.GetValues(typeof(Sfx))) _sfx[s] = Synth.Clip(s.ToString(), Synth.Effect(s));
            _drone.volume = 0f;
            _wind.volume = 0f;
            _drone.Play();
            _wind.Play();
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        AudioSource Source(string name, AudioClip clip, bool loop)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.clip = clip;
            s.loop = loop;
            s.spatialBlend = 0f;
            s.playOnAwake = false;
            return s;
        }

        void Update()
        {
            _fadeIn = Mathf.MoveTowards(_fadeIn, 1f, Time.deltaTime / 6f);
            float stress = 0f;
            var player = FirstPersonController.Instance;
            if (player != null)
            {
                var b = player.GetComponent<Breath>();
                if (b != null) stress = b.Stress;
            }
            // The drone steps back while CHITRAGUPT speaks and while the bansuri plays.
            float duck = (Chitragupt.Alpha > 0f ? 0.6f : 1f) * (_phrase.isPlaying ? 0.5f : 1f);
            _drone.volume = Mathf.MoveTowards(_drone.volume, droneVolume * duck * _fadeIn, Time.deltaTime * 0.1f);
            _wind.volume = Mathf.MoveTowards(_wind.volume, (windVolume + windStressBoost * stress) * _fadeIn, Time.deltaTime * 0.2f);
            _wind.pitch = 1f + 0.25f * stress;
        }

        /// <summary>The bansuri phrase: reserved for boons, the surface and the fourth boon.</summary>
        public static void Phrase()
        {
            if (Instance == null || Instance._phrase.isPlaying) return;
            Instance._phrase.Play();
        }

        public static void Play(Sfx kind, Vector3 at, float volume = 0.8f)
        {
            if (Instance == null || !Instance._sfx.TryGetValue(kind, out var clip)) return;
            AudioSource.PlayClipAtPoint(clip, at, volume);
        }

        public static AudioClip Get(Sfx kind) => Instance != null && Instance._sfx.TryGetValue(kind, out var c) ? c : null;
    }
}
