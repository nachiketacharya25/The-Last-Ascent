using UnityEditor;
using UnityEngine;
using static FourthBoon.EditorTools.Kit;

namespace FourthBoon.EditorTools
{
    /// <summary>
    /// Stanza I · Hima (frost). Phase change and latent heat: freeze water into bridges and seals,
    /// and choose where the heat goes. Four chambers and the first altar.
    /// </summary>
    public static class StanzaOneBuilder
    {
        public const string Scene = "Stanza1_Hima";

        [MenuItem("The Last Ascent/Build Stanza I (Hima)", priority = 1)]
        public static void Build()
        {
            Begin(Scene, new Look
            {
                title = "I  ·  HIMA", subtitle = "frost",
                light = new Color(0.78f, 0.87f, 1f), fog = new Color(0.75f, 0.82f, 0.9f), fogDistance = 30f, sa = 138.59f,
            });

            var r1 = Cistern();
            var r2 = Seal();
            var r3 = Breath();
            var r4 = FirstTest();
            var r5 = AltarRoom(90f, 100f, 1,
                "uttiṣṭhata jāgrata prāpya varān nibodhata",
                "Arise. Awake. Having received the boons, understand.",
                "The first boon is passage. And one page, returned to you.",
                "LEDGER · PAGE I — Stratospheric Veil Programme, Thermal Systems Division. Lead engineer: NACHIKET.",
                "I  ·  HIMA", "end of the first stanza");

            Link(r1, r2, 5000f, "Cistern <-> Seal (doorway)");
            Link(r2, r3, 2500f, "Seal <-> Breath (door)");
            Link(r3, r4, 2000f, "Breath <-> Test (vent)");
            Link(r4, r5, 2500f, "Test <-> Altar (door)");

            Finish(Scene, MakePlayer(new Vector3(0f, 0.05f, 2.5f)));
        }

        // Chamber 1: The Cistern. Draw heat from water to freeze a bridge; the first choice of sink.
        static ThermalNode Cistern()
        {
            const float z0 = 0f, z1 = 24f, ceil = 6f;
            var air = Room("Cistern", z0, z1, -3f, ceil, leftHole: new Rect(15f, 1f, 6f, 2.5f));
            WallZ("Cistern back wall", z0, -3f, ceil, null);
            WallZ("Cistern -> Seal", z1, -3f, 7f, new Rect(-1.5f, 0f, 3f, 3.2f));
            Channel("Cistern", z0, 8f, 14f, z1);
            WaterStrip("Cistern", 8f, 14f, air, "Ice. So much warmth, in so little water. Where did you put it?");

            // Sinks: a coolant pipe (~517 MJ headroom: the bridge fits, a careless second load does not), rock, the room.
            var steam = Steam("Cistern steam", new Vector3(5.2f, 1.6f, 9f), 3);
            Pipe("Cistern coolant pipe", 5.3f, 1.2f, 2f, 22f, 0.35f, 1400f * WaterCp, 285f, air, 3000f,
                "cistern-pipe-burst", "The coolant pipe in the Cistern burst.",
                "The pipe has broken. It carried warmth for twenty years. | I have written it down.", steam, null);
            Rock("Cistern rock face", new Vector3(-5.9f, 0f, 2f), new Vector3(-5.5f, 4.5f, 7f), air);

            SideRoom("Observation room", true, 14f, 22f, new Color(1f, 0.25f, 0.15f), 120f);
            var (intact, cracked) = Window("Cistern glass", true, 15f, 21f, 1f, 3.5f);
            AirScar(air, "cistern-air", 318f, "The Cistern was heated until its observation glass cracked.",
                "You warmed the Cistern until the glass gave. | I have written it down.", new[] { cracked }, new[] { intact });

            RoomLamp("Cistern lamp 1", 4f, ceil);
            RoomLamp("Cistern lamp 2", 12f, ceil, 700f, false);
            RoomLamp("Cistern lamp 3", 20f, ceil);

            Voice("Waking", new Vector3(-W, 0f, z0), new Vector3(W, ceil, 6f), null,
                "You are awake. Good. | Your name is written here, Nachiket. Your memory is not. I keep it. | " +
                "The way up is long, and nothing on it is free. Every warmth you take must live somewhere. | " +
                "Choose where. I will write it down.");
            Voice("Channel edge", new Vector3(-W, 0f, 6f), new Vector3(W, ceil, 8f), null,
                "The water remembers being ice. Draw its warmth out of it. | Then give that warmth somewhere to live.");
            return air;
        }

        // Chamber 2: The Seal. A weeping seal to freeze; the feed pipe is small; bursting it floods the short way.
        static ThermalNode Seal()
        {
            const float z0 = 24f, z1 = 48f, ceil = 7f;
            var air = Room("Seal", z0, z1, -3f, ceil);
            Floor("Seal floor", z0, z1);
            WallZ("Seal -> Breath", z1, -3f, ceil, new Rect(-1.5f, 0f, 3f, 3.2f));

            // The longer way: stairs up, a catwalk along the left wall, stairs down.
            for (int i = 1; i <= 12; i++)
                BoxMM($"Catwalk stair up {i}", Geo, new Vector3(-W, 0f, 25f + 0.3f * (i - 1)), new Vector3(-3.6f, 0.25f * i, 25f + 0.3f * i), Steel);
            BoxMM("Catwalk", Geo, new Vector3(-W, 2.8f, 28.6f), new Vector3(-3.6f, 3f, 44.4f), Steel);
            BoxMM("Catwalk rail", Geo, new Vector3(-3.65f, 3f, 28.6f), new Vector3(-3.6f, 4f, 44.4f), Steel);
            for (int i = 1; i <= 12; i++)
                BoxMM($"Catwalk stair down {i}", Geo, new Vector3(-W, 0f, 44.4f + 0.3f * (i - 1)), new Vector3(-3.6f, 3f - 0.25f * i + 0.25f, 44.4f + 0.3f * i), Steel);

            var flood = BoxMM("Lower walk flood", Geo, new Vector3(-W, 0f, 33f), new Vector3(W, 1.6f, 39f), WaterMat, true, false);
            flood.AddComponent<SolidWhenClear>();
            flood.SetActive(false);

            var seal = SealDoor("Seal", z1, air, out var door);
            Gate("Seal gate", door, "Sealed. Go on.").mustBeFrozen = new[] { seal };

            var steam = Steam("Seal steam", new Vector3(5.2f, 1.6f, 35f), 4);
            var floodAndSteam = new System.Collections.Generic.List<GameObject>(steam) { flood };
            // ~52 MJ headroom against a ~64 MJ seal: split the heat, or the lower walk floods.
            Pipe("Seal feed pipe", 5.3f, 1.2f, 26f, 46f, 0.25f, 150f * WaterCp, 290f, air, 1500f,
                "seal-pipe-burst", "The feed pipe in the Seal hall burst and flooded the lower walk.",
                "Steam fills the lower walk. | There is a longer way. There is always a longer way.", floodAndSteam.ToArray(), null);
            Rock("Seal rock face", new Vector3(5.5f, 0f, 40f), new Vector3(5.9f, 4.5f, 45.5f), air);
            AirScar(air, "seal-air", 318f, "The long hall of the Seal was left hot.",
                "The long hall will stay warm a while. The ledger will stay longer.", null, null);

            RoomLamp("Seal lamp 1", 30f, ceil);
            RoomLamp("Seal lamp 2", 42f, ceil);
            Lamp("Catwalk lamp", new Vector3(-4.8f, 4.6f, 36f), Current.light, 300f, 8f, false);

            Voice("Seal hall", new Vector3(-W, 0f, z0), new Vector3(W, ceil, 28f), null,
                "This door has held back the lower levels since the summer it began. | Its seal is weeping. Freeze it whole, and it will open.");
            return air;
        }

        // Chamber 3: The Breath. No pipes. Stone (slow, safe) or your own air (fast, costly).
        static ThermalNode Breath()
        {
            const float z0 = 48f, z1 = 62f, ceil = 4f;
            var air = Room("Breath", z0, z1, -3f, ceil);
            Floor("Breath floor", z0, z1);
            // Vent: sill 1.5 m (0.6 m above the ice step, out of reach from the floor), opening 2.3 m tall. One-way.
            WallZ("Breath -> Test (vent)", z1, -3f, 6f, new Rect(-1f, 1.5f, 2f, 2.3f));

            const float kg = 0.9f * 0.9f * 0.9f * 1000f;
            var step = BoxMM("Slush pool", Thermal, new Vector3(-0.45f, 0f, 60.9f), new Vector3(0.45f, 0.9f, 61.8f), WaterMat, true, false);
            var stepNode = Node(step, "Slush pool", kg * WaterCp, 278f, kg);
            AimProxy(step);
            step.AddComponent<ThermalVisual>().baseColor = new Color(0.2f, 0.32f, 0.38f, 0.65f);
            Link(stepNode, air, 600f, "Slush <-> Breath air");
            var ib = step.AddComponent<IceBridge>();
            ib.water = stepNode;
            ib.walkable = step.GetComponent<BoxCollider>();
            ib.frozenLine = "A step of ice. Climb.";

            Rock("Breath stone", new Vector3(-5.9f, 0f, 50f), new Vector3(-5.5f, 3.8f, 60f), air, 6e5f, 3e4f);
            AirScar(air, "breath-air", 313f, "Nachiket heated his own air in the Breath.",
                "You chose your own breath. It is the oldest choice. | I have written it down.", null, null);

            Lamp("Breath lamp", new Vector3(0f, ceil - 0.4f, 55f), Current.light, 500f, 12f, true);
            Voice("Breath", new Vector3(-W, 0f, z0), new Vector3(W, ceil, 51f), null,
                "No pipes here. | Only stone, which is patient, and air, which is yours.");
            return air;
        }

        // Chamber 4: The First Test. Bridge + seal, shared sinks. Every route works; the scars are the ending image.
        static ThermalNode FirstTest()
        {
            const float z0 = 62f, z1 = 90f, ceil = 6f;
            var air = Room("First Test", z0, z1, -3f, ceil, rightHole: new Rect(80f, 1f, 6f, 2.5f));
            WallZ("Test -> Altar", z1, -3f, 8f, new Rect(-1.5f, 0f, 3f, 3.2f));
            Channel("Test", z0, 70f, 76f, z1);
            WaterStrip("Test", 70f, 76f, air, "Again the water gives up its warmth. Again you must spend it.");

            var seal = SealDoor("Test", z1, air, out var door);
            Gate("Test gate", door, "Sealed. Come.").mustBeFrozen = new[] { seal };

            var galleryLamp = SideRoom("Gallery", false, 80f, 86f, new Color(1f, 0.78f, 0.55f), 450f);
            var (intact, cracked) = Window("Gallery glass", false, 80f, 86f, 1f, 3.5f);
            var steam = Steam("Test steam", new Vector3(5.2f, 1.6f, 78f), 4);
            Pipe("Test coolant pipe", 5.3f, 1.2f, 63f, 89f, 0.3f, 1500f * WaterCp, 287f, air, 2500f,
                "test-pipe-burst", "The coolant pipe in the First Test burst; the gallery went dark.",
                "The pipe is gone, and the gallery is dark. | That, too, is written.", steam, new[] { galleryLamp.gameObject });
            Rock("Test rock face", new Vector3(-5.9f, 0f, 63.5f), new Vector3(-5.5f, 4.5f, 69.5f), air);
            AirScar(air, "test-air", 318f, "The First Test was heated until the gallery glass cracked.",
                "The gallery glass has cracked. Someone stood behind it once, watching. | I have written it down.",
                new[] { cracked }, new[] { intact });

            RoomLamp("Test lamp 1", 66f, ceil);
            RoomLamp("Test lamp 2", 73f, ceil, 600f, false);
            RoomLamp("Test lamp 3", 84f, ceil);

            Voice("First Test", new Vector3(-W, 0f, z0), new Vector3(W, ceil, 66f),
                "śreyaś ca preyaś ca manuṣyam etas tau samparītya vivinakti dhīraḥ",
                "The good and the pleasant both come to every person. The wise tell them apart. | " +
                "This is the first test. Everything you have learned. Nothing for free.");
            return air;
        }
    }
}
