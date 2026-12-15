using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static FourthBoon.EditorTools.Kit;

namespace FourthBoon.EditorTools
{
    /// <summary>
    /// The surface: the first sky, ash-light, a 36 C wind, and the ark on its frame. A gantry runs out to two
    /// plinths. Left, the Berth (preyas). Right, the Ledger (shreyas). Walking into either light is the asking.
    /// Also builds the Title scene, and "Build Entire Game".
    /// </summary>
    public static class SurfaceBuilder
    {
        public const string Scene = "Surface";

        [MenuItem("The Fourth Boon/Build Surface (the Fourth Boon)", priority = 4)]
        public static void Build()
        {
            Begin(Scene, new Look
            {
                title = "THE SURFACE", subtitle = "the fourth boon",
                light = new Color(1f, 0.8f, 0.6f), fog = new Color(0.85f, 0.62f, 0.45f), fogDistance = 140f, sky = true, sa = 130.81f,
            });

            // Sun through ash: low, orange, dimmed to a few thousand lux.
            var sunGo = new GameObject("Sun through ash");
            sunGo.transform.SetParent(Geo, false);
            sunGo.transform.rotation = Quaternion.Euler(14f, -30f, 0f);
            var sun = sunGo.AddComponent<Light>();
            if (!sunGo.TryGetComponent<HDAdditionalLightData>(out _)) sunGo.AddComponent<HDAdditionalLightData>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.62f, 0.38f);
            sun.lightUnit = LightUnit.Lux;
            sun.intensity = 6000f;
            sun.shadows = LightShadows.Soft;

            // Ground: ash plain, dunes, the bones of a city.
            BoxMM("Ash plain", Geo, new Vector3(-400f, -1f, -200f), new Vector3(400f, 0f, 600f), Ground);
            for (int i = 0; i < 14; i++)
            {
                float a = i * 1.7f, r = 60f + (i * 37 % 140);
                var p = new Vector3(Mathf.Cos(a) * r, 0f, 80f + Mathf.Sin(a) * r);
                if (Mathf.Abs(p.x) < 14f && p.z < 140f) p.x += 30f * Mathf.Sign(p.x + 0.01f);
                var dune = BoxMM("Dune " + i, Geo, p + new Vector3(-12f, -1f, -6f), p + new Vector3(12f, 1.5f + i % 3, 6f), AshMat);
                dune.transform.rotation = Quaternion.Euler(0f, i * 23f, 0f);
            }
            for (int i = 0; i < 9; i++)
            {
                float x = (i % 2 == 0 ? -1 : 1) * (70f + i * 24f);
                float h = 25f + (i * 13 % 45);
                var t = BoxMM("Ruin " + i, Geo, new Vector3(x - 6f, 0f, 180f + i * 30f), new Vector3(x + 6f, h, 192f + i * 30f), Concrete);
                t.transform.rotation = Quaternion.Euler(0f, i * 11f, i % 3 == 0 ? 6f : 0f);
            }

            // The hatch Nachiket climbs out of.
            BoxMM("Hatch collar", Geo, new Vector3(-2.5f, 0f, -3f), new Vector3(2.5f, 1.2f, -2.6f), Steel);
            BoxMM("Hatch lid", Geo, new Vector3(-2.2f, 0f, -4.2f), new Vector3(2.2f, 0.15f, -2.8f), Steel).transform.rotation = Quaternion.Euler(-70f, 0f, 0f);

            // The gantry: out across the ash toward the ark.
            BoxMM("Gantry", Geo, new Vector3(-2f, 0f, 0f), new Vector3(2f, 0.4f, 112f), Steel);
            BoxMM("Gantry rail L", Geo, new Vector3(-2.05f, 0.4f, 0f), new Vector3(-2f, 1.4f, 112f), Steel);
            BoxMM("Gantry rail R", Geo, new Vector3(2f, 0.4f, 0f), new Vector3(2.05f, 1.4f, 112f), Steel);
            BoxMM("Choosing platform", Geo, new Vector3(-12f, 0f, 112f), new Vector3(12f, 0.4f, 128f), Steel);
            for (int i = 0; i < 6; i++)
                Lamp("Gantry lamp " + i, new Vector3(i % 2 == 0 ? -1.8f : 1.8f, 2.4f, 10f + i * 18f), new Color(1f, 0.85f, 0.6f), 300f, 10f, false);

            // The ark: a generation ship standing in its frame. Eleven thousand sleepers.
            var ark = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            ark.name = "The ark";
            ark.transform.SetParent(Geo, false);
            ark.transform.position = new Vector3(0f, 95f, 300f);
            ark.transform.localScale = new Vector3(34f, 90f, 34f);
            ark.GetComponent<Renderer>().sharedMaterial = Hull;
            for (int i = 0; i < 4; i++)
            {
                float ang = i * 90f * Mathf.Deg2Rad;
                var leg = BoxMM("Launch frame " + i, Geo, Vector3.zero, new Vector3(3f, 200f, 3f), Steel);
                leg.transform.position = new Vector3(Mathf.Cos(ang) * 26f, 100f, 300f + Mathf.Sin(ang) * 26f);
            }
            for (int i = 0; i < 5; i++)
                Lamp("Ark light " + i, new Vector3(i % 2 == 0 ? -18f : 18f, 30f + i * 30f, 285f), new Color(1f, 0.95f, 0.85f), 40000f, 120f, false);

            // Hot surface air: 37 C. The surface is not cold any more.
            Room("Surface", -10f, 140f, -1f, 40f, startK: 310f, openAir: true);

            // The two plinths. Left: the Berth. Right: the Ledger.
            Plinth("Berth", -8f, new Color(1f, 0.7f, 0.45f), EndingZone.Choice.Preyas,
                "THE BERTH",
                "",
                "As you ask. I will take the pages back, and you will sleep. | " +
                "You will wake under another sun, light and empty, and you will not know what you were. | Sleep, Nachiket. The ship is warm.",
                "PREYAS", "the pleasant  ·  you leave in comfort and carry nothing");
            Plinth("Ledger", 8f, new Color(0.75f, 0.85f, 1f), EndingZone.Choice.Shreyas,
                "THE LEDGER",
                "",
                "Then the ark carries the record. All of it, your name in it. | " +
                "Your berth goes to a child from the lower levels. You stay, the ledger's last witness. | " +
                "Someone always pays. This time, you chose who.",
                "SHREYAS", "the good  ·  the record travels; the witness stays");

            Voice("First sky", new Vector3(-6f, 0f, -2f), new Vector3(6f, 6f, 8f), null,
                "This is the sky you hid. | Thirty-seven degrees, at dawn, in what was winter. | " +
                "The ark leaves within the hour, with eleven thousand sleepers. Their grandchildren may arrive. They will not.");
            Voice("The asking", new Vector3(-6f, 0f, 96f), new Vector3(6f, 6f, 110f),
                "anyac chreyo 'nyad utaiva preyas",
                "The good is one thing. The pleasant is another. | " +
                "Three boons I gave. The fourth is not mine to give. You must ask for it. | " +
                "One berth is yours. Or the record is. Walk into the light of the one you ask for.");

            Finish(Scene, MakePlayer(new Vector3(0f, 0.45f, 1f)));
        }

        static void Plinth(string name, float x, Color color, EndingZone.Choice choice, string label, string sanskrit, string lines, string title, string subtitle)
        {
            BoxMM(name + " plinth", Geo, new Vector3(x - 1f, 0.4f, 121f), new Vector3(x + 1f, 1.6f, 123f), Stone);
            var l = Lamp(name + " light", new Vector3(x, 9f, 122f), color, 9000f, 16f, true, true);
            l.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            BoxMM(name + " sign", Geo, new Vector3(x - 1.2f, 1.6f, 121.9f), new Vector3(x + 1.2f, 2.2f, 122.1f), name == "Berth" ? Rubber : Stone);

            var go = new GameObject("Ending: " + name);
            go.transform.SetParent(Story, false);
            go.transform.position = new Vector3(x, 2f, 121f);
            var bc = go.AddComponent<BoxCollider>();
            bc.size = new Vector3(5f, 4f, 6f);
            bc.isTrigger = true;
            var z = go.AddComponent<EndingZone>();
            z.choice = choice;
            z.sanskrit = sanskrit;
            z.lines = lines;
            z.title = title;
            z.subtitle = subtitle;
        }

        // ───────────────────────── Title ─────────────────────────

        [MenuItem("The Fourth Boon/Build Title", priority = 5)]
        public static void BuildTitle()
        {
            Folder(Root); Folder(Root + "/Scenes"); Folder(Root + "/Settings");
            Current = new Look { light = new Color(0.78f, 0.87f, 1f) };
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Geo = new GameObject("Geometry").transform;
            Story = new GameObject("Story").transform;
            var m = Mat("Concrete", new Color(0.36f, 0.36f, 0.37f), 0.15f, 0f);
            var lampMat = Mat("Lamp", new Color(0.9f, 0.95f, 1f), 0.5f, 0f);
            lampMat.SetColor("_EmissiveColor", new Color(0.8f, 0.9f, 1f) * 400f);
            LampMat = lampMat;

            // Looking up a dark shaft toward a faint, warm sky.
            for (int i = 0; i < 4; i++)
            {
                float a = i * 90f * Mathf.Deg2Rad;
                var w = BoxMM("Shaft wall " + i, Geo, Vector3.zero, new Vector3(i % 2 == 0 ? 0.4f : 8f, 80f, i % 2 == 0 ? 8f : 0.4f), m);
                w.transform.position = new Vector3(Mathf.Cos(a) * 4f, 40f, Mathf.Sin(a) * 4f);
            }
            BoxMM("Shaft floor", Geo, new Vector3(-4f, -0.4f, -4f), new Vector3(4f, 0f, 4f), m);
            for (int i = 0; i < 6; i++)
                Lamp("Shaft lamp " + i, new Vector3(3.5f * (i % 2 == 0 ? -1 : 1), 6f + i * 12f, 0f), new Color(0.78f, 0.87f, 1f), 300f, 10f, false);
            Lamp("Sky glow", new Vector3(0f, 78f, 0f), new Color(1f, 0.6f, 0.35f), 6000f, 60f, false);

            var camGo = new GameObject("Title Camera");
            camGo.transform.position = new Vector3(0f, 1.6f, -2.5f);
            camGo.transform.rotation = Quaternion.Euler(-58f, 0f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.farClipPlane = 200f;
            camGo.AddComponent<HDAdditionalCameraData>();
            camGo.AddComponent<AudioListener>();
            camGo.tag = "MainCamera";

            var path = $"{Root}/Settings/Title Volume.asset";
            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(path) != null) AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
            profile.Add<VisualEnvironment>(true).skyType.Override(0);
            var ex = profile.Add<Exposure>(true);
            ex.mode.Override(ExposureMode.AutomaticHistogram);
            ex.limitMin.Override(-3f); ex.limitMax.Override(9f);
            var fog = profile.Add<Fog>(true);
            fog.enabled.Override(true); fog.enableVolumetricFog.Override(true); fog.meanFreePath.Override(35f);
            fog.albedo.Override(new Color(0.75f, 0.8f, 0.9f)); fog.maximumHeight.Override(100f);
            profile.Add<Tonemapping>(true).mode.Override(TonemappingMode.ACES);
            foreach (var c in profile.components) AssetDatabase.AddObjectToAsset(c, profile);
            AssetDatabase.SaveAssets();
            var vol = new GameObject("Title Volume").AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;

            var systems = new GameObject("Systems");
            systems.AddComponent<Chitragupt>();
            systems.AddComponent<AudioDirector>();
            systems.AddComponent<TitleMenu>();

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath(Flow.Title));
            SyncBuildSettings();
            Debug.Log("[The Fourth Boon] Built Title");
        }

        [MenuItem("The Fourth Boon/Build Entire Game", priority = 0)]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            BuildTitle();
            StanzaOneBuilder.Build();
            StanzaTwoBuilder.Build();
            StanzaThreeBuilder.Build();
            Build();
            EditorSceneManager.OpenScene(ScenePath(Flow.Title));
            Debug.Log("[The Fourth Boon] Entire game built: Title, three stanzas, the Surface.");
        }
    }
}
