using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// In-house sound, synthesized in code: no samples, no artists, no licences to track.
    /// Tanpura: four Karplus-Strong strings (Pa, Sa, Sa, low Sa) through a soft "jawari" waveshaper,
    /// which gives the bridge's characteristic buzz. Bansuri: a breathy sine with vibrato and meend
    /// (glides). Everything is deterministic (fixed seeds), so the game sounds the same every run.
    /// </summary>
    public static class Synth
    {
        public const int Rate = 44100;

        public static AudioClip Clip(string name, float[] data)
        {
            var c = AudioClip.Create(name, data.Length, 1, Rate, false);
            c.SetData(data, 0);
            return c;
        }

        static void Normalize(float[] d, float peak)
        {
            float m = 1e-6f;
            foreach (var v in d) m = Mathf.Max(m, Mathf.Abs(v));
            float k = peak / m;
            for (int i = 0; i < d.Length; i++) d[i] *= k;
        }

        /// <summary>Karplus-Strong pluck added into buf starting at sample `start`.</summary>
        static void Pluck(float[] buf, int start, float freq, float seconds, float decay, float gain, int seed, float jawari)
        {
            var rnd = new System.Random(seed);
            int n = Mathf.Max(2, Mathf.RoundToInt(Rate / freq));
            var ring = new float[n];
            for (int i = 0; i < n; i++) ring[i] = (float)(rnd.NextDouble() * 2.0 - 1.0);
            int len = Mathf.Min(buf.Length, start + (int)(seconds * Rate)) - start;
            int p = 0;
            for (int i = 0; i < len; i++)
            {
                int q = (p + 1) % n;
                float y = 0.5f * (ring[p] + ring[q]) * decay;
                ring[p] = y;
                p = q;
                // Jawari: the flat bridge lets the string graze it, folding energy into high partials.
                float s = (float)System.Math.Tanh(y * jawari) / Mathf.Max(1f, jawari * 0.6f);
                int idx = (start + i) % buf.Length; // wrap tails so the loop is seamless
                buf[idx] += s * gain;
            }
        }

        /// <summary>One loop of tanpura: Pa . Sa . Sa . low-Sa, each pluck ringing into the next cycle.</summary>
        public static float[] Tanpura(float sa, float cycleSeconds = 4.8f)
        {
            int len = (int)(cycleSeconds * Rate);
            var buf = new float[len];
            float step = cycleSeconds / 4f;
            float[] f = { sa * 0.75f, sa, sa, sa * 0.5f };   // Pa (mandra), Sa, Sa, Sa (mandra)
            float[] g = { 0.8f, 0.7f, 0.7f, 1f };
            for (int k = 0; k < 4; k++)
                // Per-sample loss 0.99998 -> ~5 s ring (KS averaging adds its own high-frequency damping).
                Pluck(buf, (int)(k * step * Rate), f[k], cycleSeconds * 1.6f, 0.99998f, g[k], 11 + k, 2.2f);
            Normalize(buf, 0.6f);
            return buf;
        }

        /// <summary>Low wind: brown noise with a slow swell, crossfaded into a seamless loop.</summary>
        public static float[] Wind(float seconds = 8f, int seed = 3)
        {
            int len = (int)(seconds * Rate);
            var rnd = new System.Random(seed);
            var raw = new float[len * 2];
            float b = 0f;
            for (int i = 0; i < raw.Length; i++)
            {
                b = (b + 0.02f * (float)(rnd.NextDouble() * 2 - 1)) * 0.998f;
                float swell = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * i / (Rate * 5.3f));
                raw[i] = b * swell;
            }
            var outp = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                outp[i] = raw[i + len] * t + raw[i] * (1f - t); // crossfade: end meets start
            }
            Normalize(outp, 0.5f);
            return outp;
        }

        /// <summary>A short bansuri phrase in raga Bhupali (S R G P D) ending on Sa. Degrees in semitones from Sa.</summary>
        public static float[] Bansuri(float sa, int[] degrees, float[] beats, float beatSeconds = 0.55f)
        {
            float total = 0f;
            foreach (var b in beats) total += b * beatSeconds;
            int len = (int)((total + 1.5f) * Rate);
            var buf = new float[len];
            var rnd = new System.Random(7);
            double phase = 0;
            int i0 = 0;
            float prevF = sa * Mathf.Pow(2f, degrees[0] / 12f) * 2f;
            float breathLp = 0f;
            for (int k = 0; k < degrees.Length; k++)
            {
                float f = sa * Mathf.Pow(2f, degrees[k] / 12f) * 2f; // flute sounds an octave above the drone
                int n = (int)(beats[k] * beatSeconds * Rate);
                for (int i = 0; i < n && i0 + i < len; i++)
                {
                    float t = (float)i / Rate;
                    float glide = Mathf.Clamp01(t / 0.12f);                 // meend from the previous note
                    float vib = 1f + 0.006f * Mathf.Sin(2f * Mathf.PI * 5.2f * t) * Mathf.Clamp01(t - 0.25f);
                    float freq = Mathf.Lerp(prevF, f, glide) * vib;
                    phase += 2.0 * System.Math.PI * freq / Rate;
                    float env = Mathf.Clamp01(t / 0.06f) * Mathf.Clamp01((n / (float)Rate - t) / 0.08f);
                    breathLp += 0.08f * ((float)(rnd.NextDouble() * 2 - 1) - breathLp);
                    float tone = (float)(System.Math.Sin(phase) + 0.18 * System.Math.Sin(2 * phase) + 0.05 * System.Math.Sin(3 * phase));
                    buf[i0 + i] += env * (0.85f * tone + 0.25f * breathLp);
                }
                i0 += n;
                prevF = f;
            }
            // Soft room reverb: a few decaying taps.
            int[] taps = { 1789, 2711, 4049, 6211 };
            for (int i = len - 1; i >= 0; i--)
                foreach (var tp in taps) if (i - tp >= 0) buf[i] += buf[i - tp] * 0.22f;
            Normalize(buf, 0.45f);
            return buf;
        }

        /// <summary>Short sound effects, synthesized.</summary>
        public static float[] Effect(Sfx kind)
        {
            var rnd = new System.Random((int)kind + 101);
            switch (kind)
            {
                case Sfx.Creak:
                {
                    // Ice forming: a cluster of short resonant cracks.
                    var b = new float[(int)(1.4f * Rate)];
                    for (int c = 0; c < 9; c++)
                    {
                        int at = (int)(rnd.NextDouble() * (b.Length - Rate * 0.2));
                        float f = 900f + (float)rnd.NextDouble() * 2500f;
                        for (int i = 0; i < Rate * 0.15f && at + i < b.Length; i++)
                        {
                            float t = (float)i / Rate;
                            b[at + i] += Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-t * 40f) * (float)(rnd.NextDouble() * 0.6 + 0.4);
                        }
                    }
                    Normalize(b, 0.5f); return b;
                }
                case Sfx.Hiss:
                {
                    // Steam / ash on the wind: high-passed noise with a long tail.
                    var b = new float[(int)(2.5f * Rate)];
                    float prev = 0f;
                    for (int i = 0; i < b.Length; i++)
                    {
                        float x = (float)(rnd.NextDouble() * 2 - 1);
                        float t = (float)i / Rate;
                        b[i] = (x - prev) * Mathf.Clamp01(t / 0.05f) * Mathf.Exp(-t * 1.2f);
                        prev = x;
                    }
                    Normalize(b, 0.4f); return b;
                }
                case Sfx.Clank:
                case Sfx.Door:
                {
                    // Metal: inharmonic partials of a struck plate, plus a low thud for doors.
                    float len = kind == Sfx.Door ? 3f : 1.6f;
                    var b = new float[(int)(len * Rate)];
                    float[] partials = { 1f, 2.76f, 5.4f, 8.93f };
                    float baseF = kind == Sfx.Door ? 70f : 220f;
                    for (int i = 0; i < b.Length; i++)
                    {
                        float t = (float)i / Rate;
                        float s = 0f;
                        for (int k = 0; k < partials.Length; k++) s += Mathf.Sin(2f * Mathf.PI * baseF * partials[k] * t) * Mathf.Exp(-t * (1.5f + k * 2f)) / (k + 1);
                        if (kind == Sfx.Door) s += Mathf.Sin(2f * Mathf.PI * 38f * t) * Mathf.Exp(-t * 2.5f) * Mathf.Clamp01(t / 0.3f);
                        b[i] = s;
                    }
                    Normalize(b, 0.55f); return b;
                }
                case Sfx.Crack:
                {
                    // Glass giving way.
                    var b = new float[(int)(1.2f * Rate)];
                    for (int i = 0; i < b.Length; i++)
                    {
                        float t = (float)i / Rate;
                        b[i] = (float)(rnd.NextDouble() * 2 - 1) * Mathf.Exp(-t * 9f) + Mathf.Sin(2f * Mathf.PI * 3100f * t) * Mathf.Exp(-t * 20f) * 0.5f;
                    }
                    Normalize(b, 0.6f); return b;
                }
                default: // Hum: the engine at rest, a loop
                {
                    var b = new float[Rate * 2];
                    for (int i = 0; i < b.Length; i++)
                    {
                        float t = (float)i / Rate;
                        b[i] = Mathf.Sin(2f * Mathf.PI * 55f * t) + 0.4f * Mathf.Sin(2f * Mathf.PI * 110f * t) + 0.15f * Mathf.Sin(2f * Mathf.PI * 165.5f * t);
                    }
                    Normalize(b, 0.35f); return b;
                }
            }
        }
    }

    public enum Sfx { Hum, Creak, Hiss, Clank, Door, Crack }
}
