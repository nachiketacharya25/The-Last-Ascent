using System;
using System.Collections.Generic;
using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// C.H.I.T.R.A.G.U.P.T. — keeper of the ledger. Speaks rarely, in order, never over himself.
    /// Lines are shown as subtitles (Sanskrit above, English below) until the actor's voice is recorded;
    /// drop an AudioClip into a line later without changing callers.
    /// </summary>
    public class Chitragupt : MonoBehaviour
    {
        struct Line { public string english, sanskrit; public Action after; }

        static readonly Queue<Line> Queue = new Queue<Line>();
        static Line _current;
        static float _remaining;
        static bool _speaking;

        public static string CurrentEnglish => _speaking ? _current.english : null;
        public static string CurrentSanskrit => _speaking ? _current.sanskrit : null;
        /// <summary>0..1 fade for subtitles.</summary>
        public static float Alpha { get; private set; }

        public float secondsBase = 2.5f;
        public float secondsPerChar = 0.065f;
        [Tooltip("Silence between lines. Silence is part of how he speaks.")]
        public float pause = 0.9f;
        float _gap;

        void OnEnable()
        {
            Queue.Clear();
            _speaking = false;
            Alpha = 0f;
        }

        public static void Say(string english, string sanskrit = null)
        {
            if (string.IsNullOrEmpty(english) && string.IsNullOrEmpty(sanskrit)) return;
            Queue.Enqueue(new Line { english = english, sanskrit = sanskrit });
        }

        /// <summary>Run something after everything currently queued has been said.</summary>
        public static void WhenQuiet(Action action) => Queue.Enqueue(new Line { after = action });

        void Update()
        {
            float dt = Time.deltaTime;
            if (_speaking)
            {
                _remaining -= dt;
                Alpha = Mathf.Clamp01(Mathf.Min(Alpha + dt * 2f, _remaining * 1.5f));
                if (_remaining <= 0f) { _speaking = false; _gap = pause; }
                return;
            }

            Alpha = 0f;
            if (_gap > 0f) { _gap -= dt; return; }
            if (Queue.Count == 0) return;

            var next = Queue.Dequeue();
            if (next.after != null) { next.after(); return; }
            _current = next;
            int chars = (next.english?.Length ?? 0) + (next.sanskrit?.Length ?? 0);
            _remaining = secondsBase + chars * secondsPerChar;
            _speaking = true;
        }
    }
}
