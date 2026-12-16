using UnityEditor;
using UnityEngine;
using static FourthBoon.EditorTools.Kit;

namespace FourthBoon.EditorTools
{
    /// <summary>
    /// Stanza III · Vayu (air). Convection and the stack effect: dP = rho g h (1 - T_room / T_shaft).
    /// Warm a shaft and it draws, lifting draught doors and carrying ash away. Every joule sent up a shaft is
    /// given to the sky for good, which is, at small scale, exactly how the world was warmed.
    /// </summary>
    public static class StanzaThreeBuilder
    {
        public const string Scene = "Stanza3_Vayu";
        static ThermalNode _sky;

        [MenuItem("The Last Ascent/Build Stanza III (Vayu)", priority = 3)]
        public static void Build()
        {
            Begin(Scene, new Look
            {
                title = "III  ·  VAYU", subtitle = "air",
                light = new Color(1f, 0.88f, 0.68f), fog = new Color(0.7f, 0.68f, 0.64f), fogDistance = 22f, sa = 155.56f,
            });

            // The sky above the shafts: 35 C and enormous. Heat sent here does not come back.
            // Capacity is kept modest (1e9 J/K) so float precision can still count the megajoules it receives.
            var skyGo = new GameObject("Sky");
            skyGo.transform.SetParent(Thermal, false);
            _sky = Node(skyGo, "Sky", 1e9f, 308f);
            var skyScar = skyGo.AddComponent<ScarTrigger>();
            skyScar.scarId = "vayu-sky";
            skyScar.node = _sky;
            skyScar.aboveKelvin = 308.4f; // ~400 MJ given to the sky
            skyScar.ledgerNote = "Nachiket sent more than 400 MJ of warmth up the Vayu shafts into the sky.";
            skyScar.chitraguptLine = "That warmth has gone up into the sky. It will not come back down to you. " +
                                     "This is how it was done before: a little at a time, by everyone. I have written it down.";
            skyScar.enableOnScar = new GameObject[0];
            skyScar.disableOnScar = new GameObject[0];
            skyScar.sound = Sfx.Hiss;

            var r1 = Flue();
            var r2 = AshStair();
            var r3 = ThirdTest();
            var r4 = AltarRoom(76f, 86f, 3,
                "aṇor aṇīyān mahato mahīyān",
                "Smaller than the smallest, greater than the greatest.",
                "The third boon is the truth. Read it.",
                "LEDGER · PAGE III — Incident log, year 31 of the Veil. Delivery fleet grounded by the war. Aerosol depth halved in fourteen months. " +
                "Global mean +1.9 C in four years. The engineer who wrote the dispersal model asked to be forgotten. Request granted: NACHIKET.",
                "III  ·  VAYU", "end of the third stanza");

            Link(r1, r2, 4000f, "Flue <-> Ash Stair (draught door)");
            Link(r2, r3, 2500f, "Ash Stair <-> Test (tunnel)");
            Link(r3, r4, 2500f, "Test <-> Altar (door)");

            Finish(Scene, MakePlayer(new Vector3(0f, 0.05f, 2.5f)));
        }

        // Chamber 1: The Flue. Warm the shaft: ~32 K above the room gives ~30 Pa on a 24 m column, enough to lift the door.
        static ThermalNode Flue()
        {
            const float z0 = 0f, z1 = 22f, ceil = 5f;
            var air = Room("Flue hall", z0, z1, -3f, ceil, ceilingHole: new Rect(1.75f, 12.75f, 2.5f, 2.5f));
            Floor("Flue floor", z0, z1);
            WallZ("Flue back wall", z0, -3f, ceil, null);
            WallZ("Flue -> Ash", z1, -3f, 9f, new Rect(-1.5f, 0f, 3f, 3.2f));
            var shaft = Shaft("Flue shaft", 3f, 14f, 2.5f, 24f, ceil, air, _sky);

            Door("Draught door", z1, out var door);
            var gate = Gate("Draught gate", door, "Do you hear it? The shaft is breathing. The door lifts on its breath.");
            gate.draughtShaft = shaft;
            gate.draughtPa = 30f;

            var tank = BoxMM("Cold tank", Thermal, new Vector3(-5.5f, 0f, 15f), new Vector3(-3.5f, 1.6f, 19f), Steel, true, false);
            var tankNode = Node(tank, "Cold tank", 2000f * WaterCp, 284f, 0f);
            tank.AddComponent<ThermalVisual>().baseColor = new Color(0.42f, 0.43f, 0.45f);
            Link(tankNode, air, 1000f, "Cold tank <-> air");

            Rock("Flue rock face", new Vector3(-5.9f, 0f, 3f), new Vector3(-5.5f, 4f, 9f), air);
            AirScar(air, "flue-air", 318f, "The Flue hall was heated past bearing.", "Too warm to breathe. | I have written it down.", null, null);
            RoomLamp("Flue lamp 1", 5f, ceil, 800f);
            RoomLamp("Flue lamp 2", 18f, ceil, 800f);

            Voice("Air halls", new Vector3(-W, 0f, z0), new Vector3(W, ceil, 7f),
                "vāyur yathaiko bhuvanaṃ praviṣṭo rūpaṃ rūpaṃ pratirūpo babhūva",
                "As the one air, entering the world, takes the shape of every shape. | " +
                "These are the air halls. Above us, the surface. | Warm air rises; a warm shaft pulls. Give the shaft warmth, and it will draw. | " +
                "Take the warmth from wherever you like. The sky will not complain. It never has.");
            return air;
        }

        // Chamber 2: The Ash Stair. Ash has drifted over the landing; a strong draught carries it up and away.
        static ThermalNode AshStair()
        {
            const float z0 = 22f, z1 = 44f, ceil = 9f;
            var air = Room("Ash Stair", z0, z1, -3f, ceil, ceilingHole: new Rect(1.75f, 25.75f, 2.5f, 2.5f));
            Floor("Ash floor", z0, z1);
            WallZ("Ash -> Test (tunnel)", z1, -3f, ceil, new Rect(-1.5f, 4f, 3f, 3.2f));

            // Stairs up to a landing at 4 m.
            for (int i = 1; i <= 16; i++)
                BoxMM($"Ash stair {i}", Geo, new Vector3(-1.5f, 0f, 30f + 0.35f * (i - 1)), new Vector3(1.5f, 0.25f * i, 30f + 0.35f * i), Concrete);
            BoxMM("Landing", Geo, new Vector3(-W, 0f, 35.6f), new Vector3(W, 4f, z1), Concrete);

            // The drift: a heap on the landing, in front of the tunnel.
            var pile = BoxMM("Ash drift", Geo, new Vector3(-W, 4f, 40f), new Vector3(W, 6.8f, z1), AshMat, true, false);
            var shaft = Shaft("Ash shaft", 3f, 27f, 2.5f, 30f, ceil, air, _sky);
            var drift = pile.AddComponent<AshDrift>();
            drift.shaft = shaft;
            drift.clearsAbovePa = 25f;
            drift.secondsToClear = 12f;
            drift.blocker = pile.GetComponent<Collider>();
            drift.pile = pile.transform;
            drift.clearedLine = "The ash has gone up the shaft, back to the sky it fell from.";

            Rock("Ash rock face", new Vector3(5.5f, 0f, 36f), new Vector3(5.9f, 4f, 43f), air);
            AirScar(air, "ash-air", 318f, "The Ash Stair was heated past bearing.", "The stairwell is an oven now. | I have written it down.", null, null);
            RoomLamp("Ash lamp 1", 25f, ceil, 900f);
            Lamp("Ash landing lamp", new Vector3(0f, 7.6f, 40f), Current.light, 700f, 12f, true);

            Voice("Ash", new Vector3(-W, 0f, z0), new Vector3(W, ceil, 27f), null,
                "Ash. It fell for three years after the Veil failed. | The shaft above the stair still draws, if you warm it, and keep it warm.");
            return air;
        }

        // Chamber 3: The Third Test. Every mechanic: a frozen seal, restored iron, and a shaft drawing hard.
        static ThermalNode ThirdTest()
        {
            const float z0 = 44f, z1 = 76f, ceil = 8f;
            var air = Room("Third Test", z0, z1, -3f, ceil, rightHole: new Rect(62f, 1f, 6f, 2.5f), ceilingHole: new Rect(-4.25f, 66.75f, 2.5f, 2.5f));
            WallZ("Third -> Altar", z1, -3f, 8f, new Rect(-1.5f, 0f, 3f, 3.2f));
            // Platform from the tunnel at 4 m, then stairs down to the floor.
            BoxMM("Tunnel platform", Geo, new Vector3(-W, 0f, z0), new Vector3(W, 4f, 46f), Concrete);
            for (int i = 1; i <= 16; i++)
                BoxMM($"Descent {i}", Geo, new Vector3(-1.5f, 0f, 46f + 0.3f * (i - 1)), new Vector3(1.5f, 4f - 0.25f * i + 0.25f, 46f + 0.3f * i), Concrete);
            Floor("Third floor", z0, z1);

            var seal = SealDoor("Third", z1, air, out var door);
            var lockBar = Rust("Third lock bar", Thermal, new Vector3(-2.4f, 1.4f, z1 - 0.95f), new Vector3(2.4f, 1.9f, z1 - 0.65f), 30f, "Iron again.");
            lockBar.transform.SetParent(door.transform, true);
            var shaft = Shaft("Third shaft", -3f, 68f, 2.5f, 26f, ceil, air, _sky);
            var gate = Gate("Third gate", door, "Ice, iron and air. You have learned the whole of it. Come and be told the truth.");
            gate.mustBeFrozen = new[] { seal };
            gate.mustBeRestored = new[] { lockBar };
            gate.draughtShaft = shaft;
            gate.draughtPa = 40f;

            var lamp = SideRoom("Signal room", false, 62f, 68f, new Color(0.6f, 1f, 0.7f), 300f);
            var (intact, cracked) = Window("Signal room glass", false, 62f, 68f, 1f, 3.5f);
            var steam = Steam("Third steam", new Vector3(5.2f, 1.6f, 55f), 4);
            Pipe("Third coolant pipe", 5.3f, 1.2f, 50f, 74f, 0.3f, 1200f * WaterCp, 287f, air, 2500f,
                "vayu-pipe-burst", "The coolant pipe in the Third Test burst; the signal room went dark.",
                "The pipe is gone, and the signal room is dark. | That, too, is written.", steam, new[] { lamp.gameObject });
            Rock("Third rock face", new Vector3(-5.9f, 0f, 50f), new Vector3(-5.5f, 4.5f, 58f), air);
            AirScar(air, "vayu-test-air", 318f, "The Third Test was heated until the signal room glass cracked.",
                "The signal glass has cracked. | I have written it down.", new[] { cracked }, new[] { intact });

            RoomLamp("Third lamp 1", 52f, ceil);
            RoomLamp("Third lamp 2", 64f, ceil, 600f, false);
            RoomLamp("Third lamp 3", 72f, ceil);
            Voice("Third Test", new Vector3(-W, 4f, z0), new Vector3(W, ceil, 46f), null,
                "The third test. | Freeze, restore, and draw. | Above this room is the sky. After this door, you will see it.");
            return air;
        }
    }
}
