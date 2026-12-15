using UnityEditor;
using UnityEngine;
using static FourthBoon.EditorTools.Kit;

namespace FourthBoon.EditorTools
{
    /// <summary>
    /// Stanza II · Lauha (iron). Electrochemistry and thermal expansion. Restoring rust stores 5.16 MJ/kg in
    /// the iron and wastes 0.67 J of heat per joule stored; a seized flange frees itself once hot enough to expand.
    /// The insight the stanza teaches: one task's waste can be another task's fuel.
    /// </summary>
    public static class StanzaTwoBuilder
    {
        public const string Scene = "Stanza2_Lauha";
        static Material _smoke;

        [MenuItem("The Fourth Boon/Build Stanza II (Lauha)", priority = 2)]
        public static void Build()
        {
            Begin(Scene, new Look
            {
                title = "II  ·  LAUHA", subtitle = "iron",
                light = new Color(1f, 0.74f, 0.48f), fog = new Color(0.62f, 0.45f, 0.33f), fogDistance = 26f, sa = 146.83f,
            });
            _smoke = Mat("Smoke", new Color(0.12f, 0.1f, 0.09f, 0.35f), 0.1f, 0f, true);

            var r1 = Hinge();
            var r2 = Bolt();
            var r3 = SecondTest();
            var r4 = AltarRoom(74f, 84f, 2,
                "nāyam ātmā pravacanena labhyo na medhayā na bahunā śrutena",
                "This self is not won by teaching, nor by intellect, nor by much hearing.",
                "The second boon is memory. Here is what you were.",
                "LEDGER · PAGE II — Minutes, Veil Programme review, year 19. Motion to taper the injections: defeated. " +
                "\"The mask is cheaper than the cure.\" Seconded: NACHIKET, for the thermal division.",
                "II  ·  LAUHA", "end of the second stanza");

            Link(r1, r2, 5000f, "Hinge <-> Bolt (gate)");
            Link(r2, r3, 2500f, "Bolt <-> Test (flange door)");
            Link(r3, r4, 2500f, "Test <-> Altar (lock)");

            Finish(Scene, MakePlayer(new Vector3(0f, 0.05f, 2.5f)));
        }

        // Chamber 1: The Hinge. Learn to restore; the cell's losses become heat you must place.
        static ThermalNode Hinge()
        {
            const float z0 = 0f, z1 = 22f, ceil = 6f;
            var air = Room("Hinge hall", z0, z1, -3f, ceil);
            Floor("Hinge floor", z0, z1);
            WallZ("Hinge back wall", z0, -3f, ceil, null);
            WallZ("Hinge -> Bolt", z1, -3f, 7f, new Rect(-1.5f, 0f, 3f, 3.2f));

            Door("Rusted gate", z1, out var door);
            door.GetComponent<Renderer>().sharedMaterial = RustMat;
            // 25 kg of oxide on the hinge post: 129 MJ into the iron, ~86 MJ of waste heat into the engine.
            var hinge = Rust("Hinge post", Thermal, new Vector3(-1.9f, 0f, z1 - 0.6f), new Vector3(-1.5f, 3.2f, z1 - 0.2f), 25f,
                "Iron again. The hinge remembers how to turn.");
            Gate("Rusted gate", door, "It opens. Iron is only rust that has been asked nicely.").mustBeRestored = new[] { hinge };

            var steam = Steam("Hinge steam", new Vector3(5.2f, 1.6f, 8f), 3);
            Pipe("Hinge oil line", 5.3f, 1.2f, 2f, 20f, 0.3f, 900f * WaterCp, 286f, air, 2500f,
                "hinge-pipe-burst", "The oil line in the Hinge hall burst.",
                "The line has split. Oil smoke will hang here a long while. | I have written it down.", steam, null);
            Rock("Hinge rock face", new Vector3(-5.9f, 0f, 3f), new Vector3(-5.5f, 4.5f, 9f), air);
            AirScar(air, "hinge-air", 318f, "The Hinge hall was heated past bearing.",
                "The hall is hot as a forge. | I have written it down.", null, null);

            // Dead machines, rusted where they stand.
            BoxMM("Lathe", Geo, new Vector3(2f, 0f, 12f), new Vector3(4.5f, 1.2f, 13.2f), RustMat);
            BoxMM("Press", Geo, new Vector3(-4.5f, 0f, 13f), new Vector3(-2.5f, 2.6f, 15f), RustMat);
            RoomLamp("Hinge lamp 1", 5f, ceil);
            RoomLamp("Hinge lamp 2", 16f, ceil);

            Voice("Iron halls", new Vector3(-W, 0f, z0), new Vector3(W, ceil, 7f),
                "ātmānaṃ rathinaṃ viddhi śarīraṃ ratham eva tu",
                "Know the self as the rider, and the body as the chariot. | " +
                "These are the iron halls. The old machines gave themselves to the air here, one breath at a time. | " +
                "Rust is iron that married the air. Hold R, and your engine may ask for it back. | It will cost you heat. Everything does.");
            return air;
        }

        // Chamber 2: The Bolt. A seized flange frees itself when hot. The heat must come from somewhere: the warm sump.
        static ThermalNode Bolt()
        {
            const float z0 = 22f, z1 = 46f, ceil = 7f;
            var air = Room("Bolt hall", z0, z1, -3f, ceil);
            Floor("Bolt floor", z0, z1);
            WallZ("Bolt -> Test", z1, -3f, ceil, new Rect(-1.5f, 0f, 3f, 3.2f));

            // Geothermal sump: 3 t of 45 C water in a waist-high tank. Plenty of heat, if you can carry it.
            const float sumpKg = 3000f;
            BoxMM("Sump wall N", Geo, new Vector3(1.5f, 0f, 33.8f), new Vector3(5.6f, 1.1f, 34f), Steel);
            BoxMM("Sump wall S", Geo, new Vector3(1.5f, 0f, 27f), new Vector3(5.6f, 1.1f, 27.2f), Steel);
            BoxMM("Sump wall W", Geo, new Vector3(1.5f, 0f, 27.2f), new Vector3(1.7f, 1.1f, 33.8f), Steel);
            var sump = BoxMM("Warm sump", Thermal, new Vector3(1.7f, 0.1f, 27.2f), new Vector3(5.6f, 0.95f, 33.8f), WaterMat, false, false);
            AimProxy(sump);
            var sumpNode = Node(sump, "Warm sump", sumpKg * WaterCp, 318f, sumpKg);
            sump.AddComponent<ThermalVisual>().baseColor = new Color(0.2f, 0.28f, 0.26f, 0.75f);
            Link(sumpNode, air, 2000f, "Sump <-> air");

            // The flange: 600 kg of steel, seized. ~170 K of heating (~50 MJ) and it expands free.
            var flange = Flange("Seized flange", new Vector3(-1.9f, -0.1f, z1 - 0.7f), new Vector3(1.9f, 3.6f, z1 - 0.25f), 600f, air);
            Door("Flange door", z1, out var door);
            var gate = Gate("Flange gate", door, "The steel has grown by three millimetres. It is enough. Go.");
            gate.mustBeHot = new[] { flange };
            gate.hotKelvin = 450f;
            // The flange as a hole-frame would be prettier; a plate in front reads clearly in gray-box. It slides with the door.
            flange.transform.SetParent(door.transform, true);

            var smoke = new GameObject[3];
            for (int i = 0; i < 3; i++)
            {
                smoke[i] = BoxMM("Paint smoke " + i, Story, new Vector3(-2.5f + i * 1.5f, 3.5f + i * 0.4f, z1 - 3f - i), new Vector3(-0.5f + i * 1.5f, 5.5f + i * 0.4f, z1 - 1f - i), _smoke, false, false);
                smoke[i].SetActive(false);
            }
            var flangeScar = flange.gameObject.AddComponent<ScarTrigger>();
            flangeScar.scarId = "bolt-flange-scorched";
            flangeScar.node = flange;
            flangeScar.aboveKelvin = 700f;
            flangeScar.ledgerNote = "The flange in the Bolt hall was driven to a red heat; its paint burned.";
            flangeScar.chitraguptLine = "Too much. The paint burns, and the smoke will hang here for years. I have written it down.";
            flangeScar.enableOnScar = smoke;
            flangeScar.disableOnScar = new GameObject[0];
            flangeScar.sound = Sfx.Hiss;

            Rock("Bolt rock face", new Vector3(-5.9f, 0f, 24f), new Vector3(-5.5f, 4.5f, 30f), air);
            AirScar(air, "bolt-air", 318f, "The Bolt hall was heated past bearing.", "The hall will hold this heat a long time. | I have written it down.", null, null);
            RoomLamp("Bolt lamp 1", 28f, ceil);
            RoomLamp("Bolt lamp 2", 40f, ceil);

            Voice("Bolt", new Vector3(-W, 0f, z0), new Vector3(W, ceil, 26f), null,
                "The bolts on this door have not turned in eleven years. | Steel grows when it is warm. Give it warmth, and it will let go. | " +
                "The sump is warm. Carry its heat to the steel.");
            return air;
        }

        // Chamber 3: The Second Test. A rusted lock bar AND a seized flange. The lock's waste heat can free the flange.
        static ThermalNode SecondTest()
        {
            const float z0 = 46f, z1 = 74f, ceil = 7f;
            var air = Room("Second Test", z0, z1, -3f, ceil, leftHole: new Rect(58f, 1f, 6f, 2.5f));
            Floor("Test floor", z0, z1);
            WallZ("Test -> Altar", z1, -3f, 8f, new Rect(-1.5f, 0f, 3f, 3.2f));

            // 40 kg lock bar: 206 MJ into iron, ~138 MJ of waste. The flange wants ~50 MJ of it.
            var lockBar = Rust("Lock bar", Thermal, new Vector3(-2.4f, 1.4f, z1 - 0.9f), new Vector3(2.4f, 1.9f, z1 - 0.6f), 40f,
                "The bar is iron again.");
            var flange = Flange("Second flange", new Vector3(-1.9f, -0.1f, z1 - 0.55f), new Vector3(1.9f, 3.6f, z1 - 0.25f), 600f, air);
            Door("Test lock door", z1, out var door);
            flange.transform.SetParent(door.transform, true);
            lockBar.transform.SetParent(door.transform, true); // the bar rises with the door once it is iron
            var gate = Gate("Test lock gate", door, "Iron, and heat, and patience. Come.");
            gate.mustBeRestored = new[] { lockBar };
            gate.mustBeHot = new[] { flange };
            gate.hotKelvin = 450f;

            var archiveLamp = SideRoom("Drawing office", true, 58f, 64f, new Color(1f, 0.8f, 0.6f), 350f);
            var (intact, cracked) = Window("Drawing office glass", true, 58f, 64f, 1f, 3.5f);
            var steam = Steam("Test steam", new Vector3(5.2f, 1.6f, 60f), 4);
            Pipe("Test oil line", 5.3f, 1.2f, 47f, 72f, 0.3f, 600f * WaterCp, 288f, air, 2000f,
                "lauha-pipe-burst", "The oil line in the Second Test burst; the drawing office went dark.",
                "The line is gone, and the drawing office with it. | That, too, is written.", steam, new[] { archiveLamp.gameObject });
            Rock("Test rock face", new Vector3(5.5f, 0f, 48f), new Vector3(5.9f, 4.5f, 54f), air);
            AirScar(air, "lauha-test-air", 318f, "The Second Test was heated until the drawing office glass cracked.",
                "The glass has cracked. The drawings behind it were yours. | I have written it down.", new[] { cracked }, new[] { intact });

            RoomLamp("Test lamp 1", 50f, ceil);
            RoomLamp("Test lamp 2", 62f, ceil, 600f, false);
            RoomLamp("Test lamp 3", 70f, ceil);
            Voice("Second Test", new Vector3(-W, 0f, z0), new Vector3(W, ceil, 50f), null,
                "The second test. | Here, what one task throws away, another task needs. | Look at what you waste before you waste it.");
            return air;
        }
    }
}
