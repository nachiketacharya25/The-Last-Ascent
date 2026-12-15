using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FourthBoon.EditorTools
{
    /// <summary>
    /// Renders trailer footage from the real scenes (edit mode, HDRP) as PNG sequences, and the score as a WAV
    /// built from the game's own Synth. Scenes are opened but never saved; state changes (ice, glow, rust)
    /// use MaterialPropertyBlocks so no material asset is touched.
    /// </summary>
    public static class Trailer
    {
        public const int W = 1920, H = 1080, Fps = 30;
        static readonly MaterialPropertyBlock Mpb = new MaterialPropertyBlock();

        public static void Shot(string scene, string outDir, int frames, Func<Camera> camera, Action<Camera, float> pose, int warmup = 40)
        {
            EditorSceneManager.OpenScene(Kit.ScenePath(scene));
            var cam = camera();
            Directory.CreateDirectory(outDir);
            foreach (var f in Directory.GetFiles(outDir, "*.png")) File.Delete(f);
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            var prevTarget = cam.targetTexture;
            cam.targetTexture = rt;
            try
            {
                for (int i = -warmup; i < frames; i++)
                {
                    float t = Mathf.Clamp01(i / (float)(frames - 1));
                    pose(cam, t);
                    cam.Render();
                    if (i < 0) continue; // let auto-exposure and volumetric fog settle
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
                    tex.Apply();
                    File.WriteAllBytes(Path.Combine(outDir, $"{i:0000}.png"), tex.EncodeToPNG());
                }
            }
            finally
            {
                cam.targetTexture = prevTarget;
                RenderTexture.active = null;
                UnityEngine.Object.DestroyImmediate(rt);
                UnityEngine.Object.DestroyImmediate(tex);
            }
        }

        public static Camera PlayerEyes() => GameObject.Find("Nachiket/Eyes").GetComponent<Camera>();

        /// <summary>Place the player's camera: root at feet position with yaw, eyes pitched.</summary>
        public static void Eyes(Camera cam, Vector3 eye, float yaw, float pitch)
        {
            var root = cam.transform.parent;
            root.SetPositionAndRotation(eye - new Vector3(0f, 1.65f, 0f), Quaternion.Euler(0f, yaw, 0f));
            cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        public static void Free(Camera cam, Vector3 pos, Vector3 lookAt)
        {
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(lookAt - pos));
        }

        public static void Tint(string objectPath, Color baseColor, Color emissive, float metallic = -1f)
        {
            var go = GameObject.Find(objectPath);
            if (go == null) return;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                r.GetPropertyBlock(Mpb);
                Mpb.SetColor("_BaseColor", baseColor);
                Mpb.SetColor("_EmissiveColor", emissive);
                if (metallic >= 0f) Mpb.SetFloat("_Metallic", metallic);
                r.SetPropertyBlock(Mpb);
            }
        }

        public static void Show(string objectPath, bool on)
        {
            foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
                if (go.scene.IsValid() && go.name == objectPath) go.SetActive(on);
        }

        static float Ease(float t) => t * t * (3f - 2f * t);

        /// <summary>
        /// Batch entry: Unity -batchmode -projectPath ... -executeMethod FourthBoon.EditorTools.Trailer.BatchRender
        ///   -trailerOut /abs/dir [-shots 1,2,3] [-score]
        /// (Batch mode without -nographics still renders through the GPU.)
        /// </summary>
        public static void BatchRender()
        {
            var args = Environment.GetCommandLineArgs();
            string Arg(string name) { int i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
            string root = Arg("-trailerOut") ?? throw new ArgumentException("-trailerOut is required");
            string shots = Arg("-shots") ?? "1,2,3,4,5,6,7,8";
            foreach (var s in shots.Split(','))
            {
                int n = int.Parse(s);
                RenderShot(n, Path.Combine(root, "frames"));
                Debug.Log($"[Trailer] shot {n} rendered");
            }
            if (Array.IndexOf(args, "-score") >= 0)
            {
                Score(Path.Combine(root, "score.wav"), float.Parse(Arg("-seconds") ?? "21.6", System.Globalization.CultureInfo.InvariantCulture));
                Debug.Log("[Trailer] score written");
            }
        }

        // ───────────────────────── The eight shots ─────────────────────────

        public static void RenderShot(int n, string root)
        {
            string dir = Path.Combine(root, $"s{n}");
            Color water = new Color(0.12f, 0.24f, 0.3f, 0.7f), ice = new Color(0.75f, 0.88f, 0.98f, 0.95f);
            switch (n)
            {
                case 1: // Hook: push over the channel while frost blooms across the bridge strip
                    Shot(StanzaOneBuilder.Scene, dir, 72, PlayerEyes, (c, t) =>
                    {
                        Eyes(c, new Vector3(0.6f, 1.75f, Mathf.Lerp(3.0f, 6.2f, Ease(t))), -4f, Mathf.Lerp(14f, 20f, t));
                        Tint("Thermal/Cistern bridge water", Color.Lerp(water, ice, Mathf.Clamp01(t * 0.7f)), Color.black);
                        Tint("Nachiket/Eyes/Engine core", Color.white, new Color(0.3f, 0.5f, 1f) * 6f);
                    });
                    break;
                case 2: // Title: rise up the shaft toward the warm sky
                    Shot(Flow.Title, dir, 72, () => GameObject.Find("Title Camera").GetComponent<Camera>(), (c, t) =>
                    {
                        c.transform.SetPositionAndRotation(new Vector3(0f, Mathf.Lerp(1.6f, 9f, Ease(t)), -2.5f), Quaternion.Euler(-62f, 0f, 0f));
                    });
                    break;
                case 3: // Freeze the bridge, through Nachiket's eyes, engine filling with heat
                    Shot(StanzaOneBuilder.Scene, dir, 108, PlayerEyes, (c, t) =>
                    {
                        Eyes(c, new Vector3(-0.2f, 1.75f, 6.9f), Mathf.Lerp(-6f, 4f, t), 32f);
                        float k = Ease(Mathf.Clamp01(t * 1.25f));
                        Tint("Thermal/Cistern bridge water", Color.Lerp(water, ice, k), Color.black);
                        Color core = Color.Lerp(new Color(0.3f, 0.5f, 1f), new Color(1f, 0.35f, 0.08f), k);
                        Tint("Nachiket/Eyes/Engine core", Color.white, core * Mathf.Lerp(6f, 30f, k * k));
                    });
                    break;
                case 4: // The heat goes into the pipe: it glows, then bursts
                    Shot(StanzaOneBuilder.Scene, dir, 72, PlayerEyes, (c, t) =>
                    {
                        Eyes(c, new Vector3(3.2f, 1.7f, Mathf.Lerp(4.2f, 5.0f, t)), 22f, 8f);
                        float g = Mathf.Clamp01(t / 0.62f);
                        Tint("Thermal/Cistern coolant pipe", new Color(0.32f, 0.36f, 0.4f), new Color(1f, 0.32f, 0.06f) * (g * g * 30f));
                        Tint("Nachiket/Eyes/Engine core", Color.white, new Color(1f, 0.35f, 0.08f) * Mathf.Lerp(30f, 6f, g));
                        bool burst = t > 0.62f;
                        for (int i = 0; i < 3; i++) Show("Cistern steam " + i, burst);
                    });
                    break;
                case 5: // Lauha: rust turns back to iron
                    Color rust = new Color(0.42f, 0.19f, 0.07f), iron = new Color(0.5f, 0.51f, 0.53f);
                    Shot(StanzaTwoBuilder.Scene, dir, 72, PlayerEyes, (c, t) =>
                    {
                        Eyes(c, new Vector3(Mathf.Lerp(-3.6f, -2.8f, t), 1.7f, Mathf.Lerp(15.5f, 17f, Ease(t))), 22f, 6f);
                        float k = Ease(Mathf.Clamp01(t * 1.3f - 0.1f));
                        Tint("Thermal/Hinge post", Color.Lerp(rust, iron, k), Color.black, Mathf.Lerp(0f, 0.9f, k));
                        Tint("Geometry/Rusted gate", Color.Lerp(rust, iron, k), Color.black, Mathf.Lerp(0f, 0.9f, k));
                        Tint("Nachiket/Eyes/Engine core", Color.white, new Color(1f, 0.35f, 0.08f) * Mathf.Lerp(6f, 26f, k));
                    });
                    break;
                case 6: // Vayu: look up the flue toward the sky
                    Shot(StanzaThreeBuilder.Scene, dir, 72, PlayerEyes, (c, t) =>
                    {
                        Eyes(c, new Vector3(3f, Mathf.Lerp(1.5f, 2.6f, t), 12.6f), 0f, Mathf.Lerp(-58f, -74f, Ease(t)));
                        Tint("Thermal/Flue shaft grille", new Color(0.15f, 0.15f, 0.16f), new Color(1f, 0.4f, 0.1f) * 20f);
                    });
                    break;
                case 7: // The Surface: dolly down the gantry toward the ark
                    Shot(SurfaceBuilder.Scene, dir, 108, PlayerEyes, (c, t) =>
                    {
                        Eyes(c, new Vector3(0f, 2.2f, Mathf.Lerp(6f, 34f, Ease(t))), 0f, Mathf.Lerp(-4f, -9f, t));
                    });
                    break;
                case 8: // The two plinths: the Berth and the Ledger, the ark beyond
                    Shot(SurfaceBuilder.Scene, dir, 72, PlayerEyes, (c, t) =>
                    {
                        Eyes(c, new Vector3(0f, 3.8f, Mathf.Lerp(107f, 112f, Ease(t))), 0f, -10f);
                        Show("Demon engine", false); // the outro is the world, not the tool
                        Show("Engine core", false);
                    });
                    break;
            }
        }

        // ───────────────────────── Score ─────────────────────────

        /// <summary>The game's own music, laid out on the trailer's beat grid (1.2 s), mixed and written as 16-bit WAV.</summary>
        public static void Score(string path, float seconds = 21.6f)
        {
            int rate = Synth.Rate, len = (int)(seconds * rate);
            var mix = new float[len];
            var tanpura = Synth.Tanpura(138.59f);
            var wind = Synth.Wind();
            int[] notes = { 0, 2, 4, 7, 9, 12, 9, 7, 4, 2, 4, 0 };
            float[] beats = { 1, 1, 1.5f, 1, 1, 2.5f, 1, 1, 1, 1, 1.5f, 3.5f };
            var flute = Synth.Bansuri(138.59f, notes, beats, 0.6f); // 0.6 s = half a beat of the 1.2 s grid

            for (int i = 0; i < len; i++)
            {
                float t = (float)i / rate;
                mix[i] += tanpura[i % tanpura.Length] * 0.55f;
                mix[i] += wind[i % wind.Length] * (0.10f + 0.12f * Mathf.Clamp01((t - 13.2f) / 2f));
            }
            Add(mix, flute, 10.8f, 0.42f);
            Add(mix, Synth.Effect(Sfx.Creak), 6.0f, 0.22f);
            Add(mix, Synth.Effect(Sfx.Hiss), 9.98f, 0.25f);
            Add(mix, Synth.Effect(Sfx.Clank), 12.0f, 0.2f);
            Add(mix, Synth.Effect(Sfx.Door), 19.2f, 0.35f);

            // Fade in 0.6 s, out over the last 1.8 s; then normalize to -1 dBFS.
            float peak = 1e-6f;
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / rate;
                mix[i] *= Mathf.Clamp01(t / 0.6f) * Mathf.Clamp01((seconds - t) / 1.8f);
                peak = Mathf.Max(peak, Mathf.Abs(mix[i]));
            }
            float gain = 0.89f / peak;
            using (var w = new BinaryWriter(File.Create(path)))
            {
                int bytes = len * 2;
                w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + bytes);
                w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16); w.Write((short)1); w.Write((short)1);
                w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
                w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(bytes);
                for (int i = 0; i < len; i++) w.Write((short)Mathf.Clamp(Mathf.RoundToInt(mix[i] * gain * 32767f), -32768, 32767));
            }
        }

        static void Add(float[] mix, float[] clip, float at, float gain)
        {
            int start = (int)(at * Synth.Rate);
            for (int i = 0; i < clip.Length && start + i < mix.Length; i++) mix[start + i] += clip[i] * gain;
        }
    }
}
