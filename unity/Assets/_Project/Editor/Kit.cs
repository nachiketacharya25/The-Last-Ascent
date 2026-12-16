using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Rendering.HighDefinition;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace FourthBoon.EditorTools
{
    /// <summary>How a stanza looks and sounds.</summary>
    public struct Look
    {
        public string title, subtitle;
        public Color light;       // lamp colour
        public Color fog;         // fog albedo
        public float fogDistance; // mean free path, m
        public bool sky;          // the surface: open sky
        public float sa;          // drone Sa, Hz
    }

    /// <summary>
    /// The shared level-building kit: rooms with air, walls with holes, water that freezes, seals, pipes,
    /// stone, rust, flanges, shafts, lamps, voices, altars and the player. Units SI; layout along +Z;
    /// rooms are 12 m wide (x = -6..6) with the floor at y = 0.
    /// </summary>
    public static class Kit
    {
        public const string Root = "Assets/_Project";
        public const string MatDir = Root + "/Materials";
        public const float W = 6f;
        public const float Wall = 0.4f;
        public const float AirDensity = 1.2f;   // kg/m3
        public const float AirCp = 1005f;       // J/(kg K)
        public const float WaterCp = 4186f;     // J/(kg K)
        public const float SteelCp = 490f;      // J/(kg K)
        public const float BunkerK = 283.15f;   // 10 C

        public static Transform Geo, Thermal, Links, Story;
        public static ThermalNode Bedrock;
        public static Material Concrete, FloorMaterial, Steel, RockMat, PipeMat, Glass, Cracked, WaterMat, Rubber, Stone, LampMat, Dark, SteamMat, CrackMat, RustMat, AshMat, Hull, Grille, Ground;
        public static Look Current;
        public static HUD Hud;

        public static string ScenePath(string name) => $"{Root}/Scenes/{name}.unity";

        // ───────────────────────── Scene lifecycle ─────────────────────────

        public static void Begin(string sceneName, Look look)
        {
            Folder(Root); Folder(Root + "/Scenes"); Folder(MatDir); Folder(Root + "/Settings");
            MakeMaterials();
            Current = look;

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Geo = new GameObject("Geometry").transform;
            Thermal = new GameObject("Thermal").transform;
            Links = new GameObject("Thermal Links").transform;
            Story = new GameObject("Story").transform;

            var systems = new GameObject("Systems");
            systems.AddComponent<ThermalNetwork>();
            systems.AddComponent<WorldState>();
            systems.AddComponent<Chitragupt>();
            var audio = systems.AddComponent<AudioDirector>();
            audio.sa = look.sa;
            Hud = systems.AddComponent<HUD>();
            Hud.openingTitle = look.title;
            Hud.openingSubtitle = look.subtitle;

            var bedrockGo = new GameObject("Bedrock");
            bedrockGo.transform.SetParent(Thermal, false);
            Bedrock = Node(bedrockGo, "Bedrock", 1e12f, BunkerK);

            MakeVolume(sceneName, look);
        }

        public static void Finish(string sceneName, GameObject player)
        {
            if (player != null)
            {
                Hud.engine = player.GetComponent<DemonEngine>();
                Hud.breath = player.GetComponent<Breath>();
            }
            var path = ScenePath(sceneName);
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path);
            SyncBuildSettings();
            Debug.Log($"[The Last Ascent] Built {path}");
        }

        /// <summary>Build settings follow Flow.Order, for every scene that exists.</summary>
        public static void SyncBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>();
            foreach (var name in Flow.Order)
            {
                var p = ScenePath(name);
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(p) != null) scenes.Add(new EditorBuildSettingsScene(p, true));
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ───────────────────────── Rooms and walls ─────────────────────────

        /// <summary>Side walls, ceiling, the room's air node and its zone. Holes are Rect(zMin, yMin, length, height).</summary>
        public static ThermalNode Room(string name, float z0, float z1, float yBottom, float ceil, Rect? leftHole = null, Rect? rightHole = null,
            float startK = BunkerK, Rect? ceilingHole = null, bool openAir = false)
        {
            if (!openAir)
            {
                WallX(name + " left wall", -1, z0, z1, yBottom, ceil, leftHole);
                WallX(name + " right wall", +1, z0, z1, yBottom, ceil, rightHole);
            }
            float xa = -W - Wall, xb = W + Wall, c0 = ceil, c1 = ceil + Wall;
            if (!openAir && ceilingHole == null) BoxMM(name + " ceiling", Geo, new Vector3(xa, c0, z0), new Vector3(xb, c1, z1), Concrete);
            else if (!openAir)
            {
                // Hole is Rect(xMin, zMin, width, length): four slabs around it, for a shaft.
                var h = ceilingHole.Value;
                BoxMM(name + " ceiling A", Geo, new Vector3(xa, c0, z0), new Vector3(xb, c1, h.yMin), Concrete);
                BoxMM(name + " ceiling B", Geo, new Vector3(xa, c0, h.yMax), new Vector3(xb, c1, z1), Concrete);
                BoxMM(name + " ceiling C", Geo, new Vector3(xa, c0, h.yMin), new Vector3(h.xMin, c1, h.yMax), Concrete);
                BoxMM(name + " ceiling D", Geo, new Vector3(h.xMax, c0, h.yMin), new Vector3(xb, c1, h.yMax), Concrete);
            }

            var go = new GameObject("Air: " + name);
            go.transform.SetParent(Thermal, false);
            go.transform.position = new Vector3(0f, (yBottom + ceil) / 2f, (z0 + z1) / 2f);
            var bc = go.AddComponent<BoxCollider>();
            bc.size = new Vector3(2 * W, ceil - yBottom, z1 - z0);
            bc.isTrigger = true;
            float volume = 2 * W * (z1 - z0) * ceil;
            var air = Node(go, name + " air", volume * AirDensity * AirCp, startK);
            var zone = go.AddComponent<RoomZone>();
            zone.roomName = name;
            zone.air = air;
            if (!openAir) Link(air, Bedrock, volume * 9f, name + " air <-> bedrock"); // open air is the weather's, not the rock's
            return air;
        }

        public static void WallX(string name, int side, float z0, float z1, float yBottom, float yTop, Rect? hole)
        {
            float x0 = side < 0 ? -W - Wall : W;
            float x1 = x0 + Wall;
            if (hole == null) { BoxMM(name, Geo, new Vector3(x0, yBottom, z0), new Vector3(x1, yTop, z1), Concrete); return; }
            var h = hole.Value;
            BoxMM(name + " A", Geo, new Vector3(x0, yBottom, z0), new Vector3(x1, yTop, h.xMin), Concrete);
            BoxMM(name + " B", Geo, new Vector3(x0, yBottom, h.xMax), new Vector3(x1, yTop, z1), Concrete);
            BoxMM(name + " lintel", Geo, new Vector3(x0, h.yMax, h.xMin), new Vector3(x1, yTop, h.xMax), Concrete);
            BoxMM(name + " sill", Geo, new Vector3(x0, yBottom, h.xMin), new Vector3(x1, h.yMin, h.xMax), Concrete);
        }

        /// <summary>End wall across the room. Hole is Rect(xMin, yMin, width, height).</summary>
        public static void WallZ(string name, float z, float yBottom, float yTop, Rect? hole)
        {
            float a = z - Wall / 2f, b = z + Wall / 2f, xa = -W - Wall, xb = W + Wall;
            if (hole == null) { BoxMM(name, Geo, new Vector3(xa, yBottom, a), new Vector3(xb, yTop, b), Concrete); return; }
            var h = hole.Value;
            BoxMM(name + " L", Geo, new Vector3(xa, yBottom, a), new Vector3(h.xMin, yTop, b), Concrete);
            BoxMM(name + " R", Geo, new Vector3(h.xMax, yBottom, a), new Vector3(xb, yTop, b), Concrete);
            BoxMM(name + " top", Geo, new Vector3(h.xMin, h.yMax, a), new Vector3(h.xMax, yTop, b), Concrete);
            if (h.yMin > 0f) BoxMM(name + " sill", Geo, new Vector3(h.xMin, yBottom, a), new Vector3(h.xMax, h.yMin, b), Concrete);
        }

        public static void Floor(string name, float z0, float z1, Material m = null) =>
            BoxMM(name, Geo, new Vector3(-W, -0.4f, z0), new Vector3(W, 0f, z1), m ?? FloorMaterial);

        public static void Door(string name, float z, out GameObject door, Transform parent = null) =>
            door = BoxMM(name, parent ?? Geo, new Vector3(-1.5f, 0f, z - 0.15f), new Vector3(1.5f, 3.2f, z + 0.15f), Steel, true, false);

        public static ThermalGate Gate(string name, GameObject door, string openLine)
        {
            var gate = new GameObject(name).AddComponent<ThermalGate>();
            gate.transform.SetParent(Story, false);
            gate.door = door.transform;
            gate.openLine = openLine;
            return gate;
        }

        // ───────────────────────── Water, seals, pits ─────────────────────────

        /// <summary>The 2 m strip of channel water that can become a bridge (8 cm crust, real latent heat).</summary>
        public static ThermalNode WaterStrip(string name, float za, float zb, ThermalNode air, string frozenLine)
        {
            const float depth = 0.08f;
            float kg = 2f * (zb - za) * depth * 1000f;
            var go = BoxMM(name + " bridge water", Thermal, new Vector3(-1f, -depth, za), new Vector3(1f, 0f, zb), WaterMat, true, false);
            var node = Node(go, name + " channel water", kg * WaterCp, 277f, kg);
            AimProxy(go);
            go.AddComponent<ThermalVisual>().baseColor = new Color(0.12f, 0.24f, 0.3f, 0.7f);
            Link(node, air, 800f, name + " water <-> air");
            var ib = go.AddComponent<IceBridge>();
            ib.water = node;
            ib.walkable = go.GetComponent<BoxCollider>();
            ib.frozenLine = frozenLine;

            BoxMM(name + " water L", Geo, new Vector3(-W, -0.25f, za), new Vector3(-1f, -0.15f, zb), WaterMat, false, false);
            BoxMM(name + " water R", Geo, new Vector3(1f, -0.25f, za), new Vector3(W, -0.15f, zb), WaterMat, false, false);
            Posts(za); Posts(zb);
            return node;
        }

        /// <summary>A flooded channel between za and zb, with stairs back up to the near side. Falling in is never fatal.</summary>
        public static void Channel(string name, float z0, float za, float zb, float z1)
        {
            BoxMM(name + " floor A", Geo, new Vector3(-W, -2.5f, z0), new Vector3(W, 0f, za), FloorMaterial);
            BoxMM(name + " floor B", Geo, new Vector3(-W, -2.5f, zb), new Vector3(W, 0f, z1), FloorMaterial);
            BoxMM(name + " channel bed", Geo, new Vector3(-W, -2.9f, za), new Vector3(W, -2.5f, zb), Concrete);
            for (int i = 1; i <= 10; i++)
            {
                float top = -2.5f + 0.25f * i;
                float s = za + 0.4f * (10 - i);
                BoxMM($"{name} stairs {i}", Geo, new Vector3(-5.8f, -2.5f, s), new Vector3(-3.8f, top, s + 0.4f), Concrete);
            }
        }

        static void Posts(float z)
        {
            BoxMM("Post", Geo, new Vector3(-1.2f, 0f, z - 0.1f), new Vector3(-1.05f, 1f, z + 0.1f), Steel);
            BoxMM("Post", Geo, new Vector3(1.05f, 0f, z - 0.1f), new Vector3(1.2f, 1f, z + 0.1f), Steel);
        }

        /// <summary>A trigger copy of the box so the engine can aim at water that is not yet solid.</summary>
        public static void AimProxy(GameObject go)
        {
            var proxy = new GameObject("Aim");
            proxy.transform.SetParent(go.transform, false);
            proxy.AddComponent<BoxCollider>().isTrigger = true;
        }

        /// <summary>A pressure door in the end wall at z with a water gasket. Aiming at door or gasket works on the seal.</summary>
        public static ThermalNode SealDoor(string name, float z, ThermalNode air, out GameObject door, float kg = 150f)
        {
            var sealGo = new GameObject(name + " door seal");
            sealGo.transform.SetParent(Thermal, false);
            var seal = Node(sealGo, name + " door seal", kg * WaterCp, 279f, kg);
            Link(seal, air, 600f, name + " seal <-> air");
            float s = z - Wall / 2f - 0.15f;
            foreach (var part in new[]
            {
                BoxMM("Seal L", sealGo.transform, new Vector3(-1.8f, 0f, s - 0.15f), new Vector3(-1.5f, 3.5f, s + 0.15f), Rubber, true, false),
                BoxMM("Seal R", sealGo.transform, new Vector3(1.5f, 0f, s - 0.15f), new Vector3(1.8f, 3.5f, s + 0.15f), Rubber, true, false),
                BoxMM("Seal top", sealGo.transform, new Vector3(-1.8f, 3.2f, s - 0.15f), new Vector3(1.8f, 3.5f, s + 0.15f), Rubber, true, false),
            })
            {
                var v = part.AddComponent<ThermalVisual>();
                v.node = seal;
                v.baseColor = new Color(0.16f, 0.16f, 0.17f);
            }
            Door(name + " pressure door", z, out door, sealGo.transform);
            var dv = door.AddComponent<ThermalVisual>();
            dv.node = seal;
            dv.baseColor = new Color(0.42f, 0.43f, 0.45f);
            return seal;
        }

        // ───────────────────────── Sinks ─────────────────────────

        public static GameObject Pipe(string name, float x, float y, float z0, float z1, float radius, float heatCapacity, float tempK,
            ThermalNode air, float toAir, string scarId, string note, string line, GameObject[] enable, GameObject[] disable)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(Thermal, false);
            go.transform.position = new Vector3(x, y, (z0 + z1) / 2f);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = new Vector3(radius * 2f, (z1 - z0) / 2f, radius * 2f);
            go.GetComponent<Renderer>().sharedMaterial = PipeMat;
            var node = Node(go, name, heatCapacity, tempK);
            go.AddComponent<ThermalVisual>().baseColor = new Color(0.32f, 0.36f, 0.4f);
            Link(node, air, toAir, name + " <-> air");

            var scar = go.AddComponent<ScarTrigger>();
            scar.scarId = scarId;
            scar.node = node;
            scar.aboveKelvin = 373.15f; // coolant boils, the line ruptures
            scar.ledgerNote = note;
            scar.chitraguptLine = line.Replace(" | ", " ");
            scar.enableOnScar = enable ?? new GameObject[0];
            scar.disableOnScar = disable ?? new GameObject[0];
            scar.nodeStopsAcceptingHeat = true;
            scar.sound = Sfx.Hiss;
            return go;
        }

        /// <summary>Stone: takes a quick ~40-80 MJ, then only a few MW as it drinks heat into the mountain. Slow, never breaks.</summary>
        public static ThermalNode Rock(string name, Vector3 min, Vector3 max, ThermalNode air, float heatCapacity = 3e5f, float drain = 2e4f)
        {
            var go = BoxMM(name, Thermal, min, max, RockMat, true, true);
            var node = Node(go, name, heatCapacity, BunkerK);
            node.maxAcceptTemperature = 420f;
            go.AddComponent<ThermalVisual>().baseColor = new Color(0.26f, 0.24f, 0.22f);
            Link(node, Bedrock, drain, name + " <-> bedrock");
            Link(node, air, 1500f, name + " <-> air");
            return node;
        }

        public static void AirScar(ThermalNode air, string id, float aboveK, string note, string line, GameObject[] enable, GameObject[] disable)
        {
            var scar = air.gameObject.AddComponent<ScarTrigger>();
            scar.scarId = id;
            scar.node = air;
            scar.aboveKelvin = aboveK;
            scar.ledgerNote = note;
            scar.chitraguptLine = line.Replace(" | ", " ");
            scar.enableOnScar = enable ?? new GameObject[0];
            scar.disableOnScar = disable ?? new GameObject[0];
            scar.sound = enable != null && enable.Length > 0 ? Sfx.Crack : Sfx.Hiss;
        }

        public static (GameObject intact, GameObject cracked) Window(string name, bool left, float z0, float z1, float y0, float y1)
        {
            float x = left ? -W - Wall / 2f : W + Wall / 2f;
            var intact = BoxMM(name, Geo, new Vector3(x - 0.03f, y0, z0), new Vector3(x + 0.03f, y1, z1), Glass, true, false);
            var cracked = new GameObject(name + " (cracked)");
            cracked.transform.SetParent(Geo, false);
            BoxMM("Pane", cracked.transform, new Vector3(x - 0.03f, y0, z0), new Vector3(x + 0.03f, y1, z1), Cracked, true, false);
            float zm = (z0 + z1) / 2f, ym = (y0 + y1) / 2f;
            var c1 = BoxMM("Crack", cracked.transform, new Vector3(x - 0.05f, ym - 0.01f, z0 + 0.3f), new Vector3(x + 0.05f, ym + 0.01f, z1 - 0.5f), CrackMat, false, false);
            c1.transform.RotateAround(new Vector3(x, ym, zm), Vector3.right, 18f);
            var c2 = BoxMM("Crack", cracked.transform, new Vector3(x - 0.05f, y0 + 0.2f, zm - 0.01f), new Vector3(x + 0.05f, y1 - 0.3f, zm + 0.01f), CrackMat, false, false);
            c2.transform.RotateAround(new Vector3(x, ym, zm), Vector3.right, -24f);
            cracked.SetActive(false);
            return (intact, cracked);
        }

        /// <summary>A side room seen through a window: floor, ceiling, walls, something left behind, a lamp.</summary>
        public static Light SideRoom(string name, bool left, float z0, float z1, Color lampColor, float lumens)
        {
            float s = left ? -1f : 1f;
            float inner = s * (W + Wall), outer = s * 9.5f, back = s * 9.9f;
            Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            BoxMM(name + " floor", Geo, V(Mathf.Min(inner, outer), -0.4f, z0 - 0.4f), V(Mathf.Max(inner, outer), 0f, z1 + 0.4f), FloorMaterial);
            BoxMM(name + " ceiling", Geo, V(Mathf.Min(inner, outer), 4f, z0 - 0.4f), V(Mathf.Max(inner, outer), 4.4f, z1 + 0.4f), Concrete);
            BoxMM(name + " back", Geo, V(Mathf.Min(outer, back), 0f, z0 - 0.4f), V(Mathf.Max(outer, back), 4f, z1 + 0.4f), Concrete);
            BoxMM(name + " end A", Geo, V(Mathf.Min(inner, outer), 0f, z0 - 0.8f), V(Mathf.Max(inner, outer), 4f, z0 - 0.4f), Concrete);
            BoxMM(name + " end B", Geo, V(Mathf.Min(inner, outer), 0f, z1 + 0.4f), V(Mathf.Max(inner, outer), 4f, z1 + 0.8f), Concrete);
            BoxMM(name + " desk", Geo, V(s * 8.3f - 0.5f, 0f, z0 + 1.5f), V(s * 8.3f + 0.5f, 0.8f, z1 - 1.5f), Steel);
            return Lamp(name + " lamp", V(s * 8.6f, 3.4f, (z0 + z1) / 2f), lampColor, lumens, 7f, false);
        }

        public static GameObject[] Steam(string name, Vector3 at, int puffs)
        {
            var list = new List<GameObject>();
            for (int i = 0; i < puffs; i++)
            {
                var p = BoxMM(name + " " + i, Story, at + new Vector3(-0.4f * i, 0.35f * i, 1.1f * i), at + new Vector3(-0.4f * i + 0.9f, 0.35f * i + 1.4f, 1.1f * i + 1.2f), SteamMat, false, false);
                p.SetActive(false);
                list.Add(p);
            }
            return list.ToArray();
        }

        // ───────────────────────── Iron and air (Stanzas II and III) ─────────────────────────

        /// <summary>Rusted iron: hold R to reduce it back. kg of Fe2O3 sets the chemical work (5.16 MJ/kg).</summary>
        public static RustNode Rust(string name, Transform parent, Vector3 min, Vector3 max, float kg, string restoredLine)
        {
            var go = BoxMM(name, parent ?? Thermal, min, max, RustMat, true, false);
            var r = go.AddComponent<RustNode>();
            r.displayName = name;
            r.rustKg = kg;
            r.restoredLine = restoredLine;
            return r;
        }

        /// <summary>A seized steel flange: heat it and it expands free. Its own node, glowing as it heats.</summary>
        public static ThermalNode Flange(string name, Vector3 min, Vector3 max, float steelKg, ThermalNode air)
        {
            var go = BoxMM(name, Thermal, min, max, Steel, true, false);
            var n = Node(go, name, steelKg * SteelCp, BunkerK);
            var v = go.AddComponent<ThermalVisual>();
            v.baseColor = new Color(0.42f, 0.43f, 0.45f);
            v.glowStart = 420f; v.glowFull = 700f; // steel: dull glow well below red heat reads as "hot" to a player
            Link(n, air, 400f, name + " <-> air");
            return n;
        }

        /// <summary>
        /// A vertical shaft rising through the ceiling from a grille on the floor. Its air node is compared with
        /// the room for the stack effect, and it loses heat upward to the sky: heat that is gone for good.
        /// </summary>
        public static ThermalNode Shaft(string name, float x, float z, float size, float height, float ceil, ThermalNode room, ThermalNode sky)
        {
            float h = size / 2f;
            var go = BoxMM(name + " grille", Thermal, new Vector3(x - h, 0f, z - h), new Vector3(x + h, 0.25f, z + h), Grille, true, false);
            float vol = size * size * height;
            var n = Node(go, name, vol * AirDensity * AirCp, BunkerK);
            n.stackReference = room;
            n.stackHeight = height;
            n.maxAcceptTemperature = 420f; // sheet-metal flue: past ~150 C the old soot would catch
            var vis = go.AddComponent<ThermalVisual>();
            vis.baseColor = new Color(0.15f, 0.15f, 0.16f);
            // Throat: four walls rising from the ceiling opening; you can see up it.
            BoxMM(name + " throat N", Geo, new Vector3(x - h - Wall, ceil, z + h), new Vector3(x + h + Wall, ceil + height, z + h + Wall), Concrete);
            BoxMM(name + " throat S", Geo, new Vector3(x - h - Wall, ceil, z - h - Wall), new Vector3(x + h + Wall, ceil + height, z - h), Concrete);
            BoxMM(name + " throat E", Geo, new Vector3(x + h, ceil, z - h), new Vector3(x + h + Wall, ceil + height, z + h), Concrete);
            BoxMM(name + " throat W", Geo, new Vector3(x - h - Wall, ceil, z - h), new Vector3(x - h, ceil + height, z + h), Concrete);
            BoxMM(name + " cap", Geo, new Vector3(x - h - Wall, ceil + height, z - h - Wall), new Vector3(x + h + Wall, ceil + height + Wall, z + h + Wall), Grille);
            Lamp(name + " sky glimmer", new Vector3(x, ceil + height - 1f, z), new Color(1f, 0.75f, 0.5f), 200f, height, false);
            // Updraft carries heat away: conductance grows with flow in reality; a fixed value is the gray-box.
            Link(n, sky, 25000f, name + " -> sky");
            Link(n, room, 3000f, name + " <-> room");
            return n;
        }

        // ───────────────────────── Light, story, player ─────────────────────────

        public static Light Lamp(string name, Vector3 pos, Color color, float lumens, float range, bool shadows, bool spot = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(Geo, false);
            go.transform.position = pos;
            var l = go.AddComponent<Light>();
            if (!go.TryGetComponent<HDAdditionalLightData>(out _)) go.AddComponent<HDAdditionalLightData>();
            l.type = spot ? LightType.Spot : LightType.Point;
            if (spot) { l.spotAngle = 55f; l.innerSpotAngle = 30f; }
            l.color = color;
            l.lightUnit = LightUnit.Lumen;
            l.intensity = lumens;
            l.range = range;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            if (!spot)
            {
                var f = BoxMM(name + " fixture", go.transform, Vector3.zero, new Vector3(0.5f, 0.1f, 0.2f), LampMat, false, false);
                f.transform.position = pos + new Vector3(0f, 0.2f, 0f);
            }
            return l;
        }

        public static Light RoomLamp(string name, float z, float ceil, float lumens = 900f, bool shadows = true) =>
            Lamp(name, new Vector3(0f, ceil - 0.5f, z), Current.light, lumens, 15f, shadows);

        public static void Voice(string name, Vector3 min, Vector3 max, string sanskrit, string line)
        {
            var go = new GameObject("Voice: " + name);
            go.transform.SetParent(Story, false);
            go.transform.position = (min + max) / 2f;
            var bc = go.AddComponent<BoxCollider>();
            bc.size = max - min;
            bc.isTrigger = true;
            var v = go.AddComponent<VoiceTrigger>();
            v.sanskrit = sanskrit ?? "";
            v.line = line;
        }

        /// <summary>The altar room at the end of a stanza: a plinth, the ledger on it, a shaft of light, the boon.</summary>
        public static ThermalNode AltarRoom(float z0, float z1, int boon, string sanskrit, string translation, string grantLine, string page, string endTitle, string endSubtitle)
        {
            float ceil = 8f;
            var air = Room("Altar", z0, z1, -3f, ceil);
            Floor("Altar floor", z0, z1, Stone);
            WallZ("Altar end wall", z1, -3f, ceil, null);
            float zm = (z0 + z1) / 2f + 0.5f;
            BoxMM("Altar plinth", Geo, new Vector3(-0.8f, 0f, zm - 0.8f), new Vector3(0.8f, 1f, zm + 0.8f), Stone);
            BoxMM("Altar ledger", Geo, new Vector3(-0.35f, 1f, zm - 0.3f), new Vector3(0.35f, 1.06f, zm + 0.3f), Rubber);
            var spot = Lamp("Altar light", new Vector3(0f, ceil - 0.4f, zm), new Color(1f, 0.86f, 0.66f), 4000f, 14f, true, true);
            spot.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            Lamp("Altar fill", new Vector3(0f, 3f, z0 + 1.5f), Current.light, 150f, 8f, false);

            var go = new GameObject("Boon Altar");
            go.transform.SetParent(Story, false);
            go.transform.position = new Vector3(0f, ceil / 2f, zm);
            var bc = go.AddComponent<BoxCollider>();
            bc.size = new Vector3(2 * W, ceil, (z1 - z0) - 3f);
            bc.isTrigger = true;
            var altar = go.AddComponent<BoonAltar>();
            altar.boonNumber = boon;
            altar.sanskrit = sanskrit;
            altar.translation = translation;
            altar.grantLine = grantLine;
            altar.page = page;
            altar.stanzaEndTitle = endTitle;
            altar.stanzaEndSubtitle = endSubtitle;
            return air;
        }

        public static GameObject MakePlayer(Vector3 at, float yaw = 0f)
        {
            var p = new GameObject("Nachiket");
            p.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            var cc = p.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.3f; cc.slopeLimit = 50f;

            var pivot = new GameObject("Eyes").transform;
            pivot.SetParent(p.transform, false);
            pivot.localPosition = new Vector3(0f, 1.65f, 0f);
            var cam = pivot.gameObject.AddComponent<Camera>();
            cam.nearClipPlane = 0.03f;
            cam.farClipPlane = Current.sky ? 2000f : 300f;
            cam.fieldOfView = 70f;
            pivot.gameObject.AddComponent<HDAdditionalCameraData>();
            pivot.gameObject.AddComponent<AudioListener>();
            pivot.gameObject.tag = "MainCamera";

            // The engine: worn casing, a core that glows with stored heat. No colliders, or it would aim at itself.
            var casing = BoxMM("Demon engine", pivot, Vector3.zero, new Vector3(0.12f, 0.1f, 0.3f), Steel, false, false);
            casing.transform.localPosition = new Vector3(0.23f, -0.25f, 0.47f);
            var core = BoxMM("Engine core", pivot, Vector3.zero, new Vector3(0.06f, 0.035f, 0.22f), LampMat, false, false);
            core.transform.localPosition = new Vector3(0.23f, -0.19f, 0.47f);
            core.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            casing.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

            var fpc = p.AddComponent<FirstPersonController>();
            fpc.cameraPivot = pivot;
            var engine = p.AddComponent<DemonEngine>();
            engine.aimCamera = cam;
            engine.coreRenderer = core.GetComponent<Renderer>();
            p.AddComponent<Breath>();
            return p;
        }

        // ───────────────────────── Look ─────────────────────────

        static void MakeVolume(string sceneName, Look look)
        {
            string path = $"{Root}/Settings/{sceneName} Volume.asset";
            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(path) != null) AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            var env = profile.Add<VisualEnvironment>(true);
            if (look.sky)
            {
                env.skyType.Override((int)SkyType.Gradient);
                var sky = profile.Add<GradientSky>(true);
                sky.top.Override(new Color(0.32f, 0.26f, 0.22f));      // ash overhead
                sky.middle.Override(new Color(0.95f, 0.55f, 0.3f));    // a burnt horizon
                sky.bottom.Override(new Color(0.2f, 0.18f, 0.17f));
                sky.gradientDiffusion.Override(1.6f);
            }
            else env.skyType.Override(0); // underground: no sky, only the light we place

            var exposure = profile.Add<Exposure>(true);
            exposure.mode.Override(ExposureMode.AutomaticHistogram);
            exposure.limitMin.Override(-3f);
            exposure.limitMax.Override(look.sky ? 14f : 9f);
            var fog = profile.Add<Fog>(true);
            fog.enabled.Override(true);
            fog.enableVolumetricFog.Override(true);
            fog.meanFreePath.Override(look.fogDistance);
            fog.albedo.Override(look.fog);
            fog.maximumHeight.Override(look.sky ? 120f : 60f);
            profile.Add<Tonemapping>(true).mode.Override(TonemappingMode.ACES);
            profile.Add<Bloom>(true).intensity.Override(0.25f);

            foreach (var c in profile.components) AssetDatabase.AddObjectToAsset(c, profile);
            AssetDatabase.SaveAssets();

            var go = new GameObject("Stanza Volume");
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }

        static void MakeMaterials()
        {
            Concrete = Mat("Concrete", new Color(0.36f, 0.36f, 0.37f), 0.15f, 0f);
            FloorMaterial = Mat("Floor", new Color(0.28f, 0.28f, 0.29f), 0.25f, 0f);
            Steel = Mat("Steel", new Color(0.42f, 0.43f, 0.45f), 0.45f, 0.9f);
            RockMat = Mat("Rock", new Color(0.26f, 0.24f, 0.22f), 0.08f, 0f);
            PipeMat = Mat("Pipe", new Color(0.32f, 0.36f, 0.4f), 0.5f, 0.85f);
            Rubber = Mat("Seal", new Color(0.16f, 0.16f, 0.17f), 0.3f, 0f);
            Stone = Mat("Altar Stone", new Color(0.5f, 0.47f, 0.43f), 0.2f, 0f);
            Dark = Mat("Dark", new Color(0.05f, 0.05f, 0.05f), 0.1f, 0f);
            CrackMat = Mat("Crack", new Color(0.04f, 0.04f, 0.05f), 0.6f, 0f);
            RustMat = Mat("Rust", new Color(0.42f, 0.19f, 0.07f), 0.1f, 0f);
            AshMat = Mat("Ash", new Color(0.33f, 0.32f, 0.31f), 0.02f, 0f);
            Hull = Mat("Hull", new Color(0.62f, 0.64f, 0.66f), 0.55f, 0.8f);
            Grille = Mat("Grille", new Color(0.15f, 0.15f, 0.16f), 0.4f, 0.9f);
            Ground = Mat("Ground", new Color(0.3f, 0.29f, 0.28f), 0.05f, 0f);
            LampMat = Mat("Lamp", new Color(0.9f, 0.95f, 1f), 0.5f, 0f);
            LampMat.SetColor("_EmissiveColor", new Color(0.8f, 0.9f, 1f) * 400f);
            Glass = Mat("Glass", new Color(0.7f, 0.82f, 0.9f, 0.18f), 0.95f, 0f, true);
            Cracked = Mat("Glass Cracked", new Color(0.85f, 0.88f, 0.9f, 0.55f), 0.6f, 0f, true);
            WaterMat = Mat("Water", new Color(0.12f, 0.24f, 0.3f, 0.7f), 0.95f, 0f, true);
            SteamMat = Mat("Steam", new Color(0.92f, 0.94f, 0.96f, 0.22f), 0.2f, 0f, true);
        }

        public static Material Mat(string name, Color c, float smooth, float metal, bool transparent = false)
        {
            string path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("HDRP/Lit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", smooth);
            m.SetFloat("_Metallic", metal);
            m.SetFloat("_SurfaceType", transparent ? 1f : 0f);
            if (transparent) m.SetFloat("_BlendMode", 0f);
            HDMaterial.ValidateMaterial(m);
            EditorUtility.SetDirty(m);
            return m;
        }

        // ───────────────────────── Primitives ─────────────────────────

        public static ThermalNode Node(GameObject go, string display, float heatCapacity, float tempK, float waterKg = 0f)
        {
            var n = go.AddComponent<ThermalNode>();
            n.displayName = display;
            n.heatCapacity = heatCapacity;
            n.temperature = tempK;
            n.waterMassKg = waterKg;
            return n;
        }

        public static void Link(ThermalNode a, ThermalNode b, float g, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(Links, false);
            var l = go.AddComponent<ThermalLink>();
            l.a = a; l.b = b; l.conductance = g;
        }

        public static GameObject BoxMM(string name, Transform parent, Vector3 min, Vector3 max, Material m, bool collider = true, bool isStatic = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = (min + max) / 2f;
            go.transform.localScale = new Vector3(Mathf.Abs(max.x - min.x), Mathf.Abs(max.y - min.y), Mathf.Abs(max.z - min.z));
            go.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            go.isStatic = isStatic;
            return go;
        }

        public static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int i = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path.Substring(0, i), path.Substring(i + 1));
        }
    }
}
