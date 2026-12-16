// The four scenes, ported from StanzaOne/Two/Three/SurfaceBuilder.cs with every number kept.
import { World, W, rect, WaterCp } from './world.js';
import { Ledger } from './ledger.js';
import { say, sayLines, whenQuiet, bus } from './voice.js';

const V = (x, y, z) => [x, y, z];
const rgb = (r, g, b) => [r, g, b, 1];
const DOOR = rect(-1.5, 0, 3, 3.2);

export const Order = ['hima', 'lauha', 'vayu', 'surface'];
export const build = { hima: buildHima, lauha: buildLauha, vayu: buildVayu, surface: buildSurface };

// ═════════════════ Stanza I · Hima (frost): phase change and latent heat ═════════════════
export function buildHima() {
  const w = new World('hima', { title: 'I  ·  HIMA', subtitle: 'frost', light: rgb(0.78, 0.87, 1), fog: rgb(0.75, 0.82, 0.9), fogDistance: 30, sa: 138.59 });
  const r1 = cistern(w), r2 = seal(w), r3 = breath(w), r4 = firstTest(w);
  const r5 = w.altarRoom(90, 100, 1,
    'uttiṣṭhata jāgrata prāpya varān nibodhata',
    'Arise. Awake. Having received the boons, understand.',
    'The first boon is passage. And one page, returned to you.',
    'LEDGER · PAGE I — Stratospheric Veil Programme, Thermal Systems Division. Lead engineer: NACHIKET.',
    'I  ·  HIMA', 'end of the first stanza');
  w.link(r1, r2, 5000); w.link(r2, r3, 2500); w.link(r3, r4, 2000); w.link(r4, r5, 2500);
  return w;
}

function cistern(w) {
  const z0 = 0, z1 = 24, ceil = 6;
  const air = w.room('Cistern', z0, z1, -3, ceil, { leftHole: rect(15, 1, 6, 2.5) });
  w.wallZ('Cistern back wall', z0, -3, ceil, null);
  w.wallZ('Cistern -> Seal', z1, -3, 7, DOOR);
  w.channel('Cistern', z0, 8, 14, z1);
  w.waterStrip('Cistern', 8, 14, air, 'Ice. So much warmth, in so little water. Where did you put it?');

  // Sinks: a coolant pipe (~517 MJ headroom: the bridge fits, a careless second load does not), rock, the room.
  const steam = w.steam('Cistern steam', V(5.2, 1.6, 9), 3);
  w.pipe('Cistern coolant pipe', 5.3, 1.2, 2, 22, 0.35, 1400 * WaterCp, 285, air, 3000,
    'cistern-pipe-burst', 'The coolant pipe in the Cistern burst.',
    'The pipe has broken. It carried warmth for twenty years. | I have written it down.', steam);
  w.rock('Cistern rock face', V(-5.9, 0, 2), V(-5.5, 4.5, 7), air);

  w.sideRoom('Observation room', true, 14, 22, rgb(1, 0.25, 0.15), 120);
  const { intact, cracked } = w.window('Cistern glass', true, 15, 21, 1, 3.5);
  w.airScar(air, 'cistern-air', 318, 'The Cistern was heated until its observation glass cracked.',
    'You warmed the Cistern until the glass gave. | I have written it down.', cracked, intact);

  w.roomLamp('Cistern lamp 1', 4, ceil);
  w.roomLamp('Cistern lamp 2', 12, ceil, 700, false);
  w.roomLamp('Cistern lamp 3', 20, ceil);

  w.voice('Waking', V(-W, 0, z0), V(W, ceil, 6), null,
    'You are awake. Good. | Your name is written here, Nachiket. Your memory is not. I keep it. | ' +
    'The way up is long, and nothing on it is free. Every warmth you take must live somewhere. | Choose where. I will write it down.');
  w.voice('Channel edge', V(-W, 0, 6), V(W, ceil, 8), null,
    'The water remembers being ice. Draw its warmth out of it. | Then give that warmth somewhere to live.');
  return air;
}

function seal(w) {
  const z0 = 24, z1 = 48, ceil = 7;
  const air = w.room('Seal', z0, z1, -3, ceil);
  w.floor('Seal floor', z0, z1);
  w.wallZ('Seal -> Breath', z1, -3, ceil, DOOR);

  // The longer way: stairs up, a catwalk along the left wall, stairs down.
  for (let i = 1; i <= 12; i++) w.box(`Catwalk stair up ${i}`, V(-W, 0, 25 + 0.3 * (i - 1)), V(-3.6, 0.25 * i, 25 + 0.3 * i), 'steel');
  w.box('Catwalk', V(-W, 2.8, 28.6), V(-3.6, 3, 44.4), 'steel');
  w.box('Catwalk rail', V(-3.65, 3, 28.6), V(-3.6, 4, 44.4), 'steel');
  for (let i = 1; i <= 12; i++) w.box(`Catwalk stair down ${i}`, V(-W, 0, 44.4 + 0.3 * (i - 1)), V(-3.6, 3 - 0.25 * i + 0.25, 44.4 + 0.3 * i), 'steel');

  const flood = w.box('Lower walk flood', V(-W, 0, 33), V(W, 1.6, 39), 'water', true);
  flood.active = false;

  const { seal: sealNode, door } = w.sealDoor('Seal', z1, air);
  w.gate('Seal gate', door, 'Sealed. Go on.', { mustBeFrozen: [sealNode] });

  const steam = w.steam('Seal steam', V(5.2, 1.6, 35), 4);
  // ~52 MJ headroom against a ~64 MJ seal: split the heat, or the lower walk floods.
  w.pipe('Seal feed pipe', 5.3, 1.2, 26, 46, 0.25, 150 * WaterCp, 290, air, 1500,
    'seal-pipe-burst', 'The feed pipe in the Seal hall burst and flooded the lower walk.',
    'Steam fills the lower walk. | There is a longer way. There is always a longer way.', [...steam, flood]);
  w.rock('Seal rock face', V(5.5, 0, 40), V(5.9, 4.5, 45.5), air);
  w.airScar(air, 'seal-air', 318, 'The long hall of the Seal was left hot.', 'The long hall will stay warm a while. The ledger will stay longer.');

  w.roomLamp('Seal lamp 1', 30, ceil);
  w.roomLamp('Seal lamp 2', 42, ceil);
  w.lamp('Catwalk lamp', V(-4.8, 4.6, 36), w.look.light, 300, 8, false);
  w.voice('Seal hall', V(-W, 0, z0), V(W, ceil, 28), null,
    'This door has held back the lower levels since the summer it began. | Its seal is weeping. Freeze it whole, and it will open.');
  return air;
}

function breath(w) {
  const z0 = 48, z1 = 62, ceil = 4;
  const air = w.room('Breath', z0, z1, -3, ceil);
  w.floor('Breath floor', z0, z1);
  // Vent: sill 1.5 m (0.6 m above the ice step, out of reach from the floor), opening 2.3 m tall. One-way.
  w.wallZ('Breath -> Test (vent)', z1, -3, 6, rect(-1, 1.5, 2, 2.3));

  const kg = 0.9 * 0.9 * 0.9 * 1000;
  const stepNode = w.node('Slush pool', kg * WaterCp, 278, kg);
  const step = w.box('Slush pool', V(-0.45, 0, 60.9), V(0.45, 0.9, 61.8), 'water', true, { aim: true, node: stepNode, vis: { base: [0.2, 0.32, 0.38, 0.65] } });
  step.solid = false;
  w.link(stepNode, air, 600);
  w.bridges.push({ water: stepNode, box: step, meltsBelow: 0.5, frozenLine: 'A step of ice. Climb.', solid: false, announced: false });

  w.rock('Breath stone', V(-5.9, 0, 50), V(-5.5, 3.8, 60), air, 6e5, 3e4);
  w.airScar(air, 'breath-air', 313, 'Nachiket heated his own air in the Breath.', 'You chose your own breath. It is the oldest choice. | I have written it down.');

  w.lamp('Breath lamp', V(0, ceil - 0.4, 55), w.look.light, 500, 12, true);
  w.voice('Breath', V(-W, 0, z0), V(W, ceil, 51), null, 'No pipes here. | Only stone, which is patient, and air, which is yours.');
  return air;
}

function firstTest(w) {
  const z0 = 62, z1 = 90, ceil = 6;
  const air = w.room('First Test', z0, z1, -3, ceil, { rightHole: rect(80, 1, 6, 2.5) });
  w.wallZ('Test -> Altar', z1, -3, 8, DOOR);
  w.channel('Test', z0, 70, 76, z1);
  w.waterStrip('Test', 70, 76, air, 'Again the water gives up its warmth. Again you must spend it.');

  const { seal: sealNode, door } = w.sealDoor('Test', z1, air);
  w.gate('Test gate', door, 'Sealed. Come.', { mustBeFrozen: [sealNode] });

  const galleryLamp = w.sideRoom('Gallery', false, 80, 86, rgb(1, 0.78, 0.55), 450);
  const { intact, cracked } = w.window('Gallery glass', false, 80, 86, 1, 3.5);
  const steam = w.steam('Test steam', V(5.2, 1.6, 78), 4);
  w.pipe('Test coolant pipe', 5.3, 1.2, 63, 89, 0.3, 1500 * WaterCp, 287, air, 2500,
    'test-pipe-burst', 'The coolant pipe in the First Test burst; the gallery went dark.',
    'The pipe is gone, and the gallery is dark. | That, too, is written.', steam, [galleryLamp]);
  w.rock('Test rock face', V(-5.9, 0, 63.5), V(-5.5, 4.5, 69.5), air);
  w.airScar(air, 'test-air', 318, 'The First Test was heated until the gallery glass cracked.',
    'The gallery glass has cracked. Someone stood behind it once, watching. | I have written it down.', cracked, intact);

  w.roomLamp('Test lamp 1', 66, ceil);
  w.roomLamp('Test lamp 2', 73, ceil, 600, false);
  w.roomLamp('Test lamp 3', 84, ceil);
  w.voice('First Test', V(-W, 0, z0), V(W, ceil, 66),
    'śreyaś ca preyaś ca manuṣyam etas tau samparītya vivinakti dhīraḥ',
    'The good and the pleasant both come to every person. The wise tell them apart. | This is the first test. Everything you have learned. Nothing for free.');
  return air;
}

// ═════════════════ Stanza II · Lauha (iron): electrochemistry and expansion ═════════════════
export function buildLauha() {
  const w = new World('lauha', { title: 'II  ·  LAUHA', subtitle: 'iron', light: rgb(1, 0.74, 0.48), fog: rgb(0.62, 0.45, 0.33), fogDistance: 26, sa: 146.83 });
  const r1 = hinge(w), r2 = bolt(w), r3 = secondTest(w);
  const r4 = w.altarRoom(74, 84, 2,
    'nāyam ātmā pravacanena labhyo na medhayā na bahunā śrutena',
    'This self is not won by teaching, nor by intellect, nor by much hearing.',
    'The second boon is memory. Here is what you were.',
    'LEDGER · PAGE II — Minutes, Veil Programme review, year 19. Motion to taper the injections: defeated. ' +
    '"The mask is cheaper than the cure." Seconded: NACHIKET, for the thermal division.',
    'II  ·  LAUHA', 'end of the second stanza');
  w.link(r1, r2, 5000); w.link(r2, r3, 2500); w.link(r3, r4, 2500);
  return w;
}

function hinge(w) {
  const z0 = 0, z1 = 22, ceil = 6;
  const air = w.room('Hinge hall', z0, z1, -3, ceil);
  w.floor('Hinge floor', z0, z1);
  w.wallZ('Hinge back wall', z0, -3, ceil, null);
  w.wallZ('Hinge -> Bolt', z1, -3, 7, DOOR);

  const door = w.door('Rusted gate', z1);
  door.mat = 'rust';
  // 25 kg of oxide on the hinge post: 129 MJ into the iron, ~86 MJ of waste heat into the engine.
  const post = w.rustBox('Hinge post', V(-1.9, 0, z1 - 0.6), V(-1.5, 3.2, z1 - 0.2), 25, 'Iron again. The hinge remembers how to turn.');
  w.gate('Rusted gate', door, 'It opens. Iron is only rust that has been asked nicely.', { mustBeRestored: [post] });

  const steam = w.steam('Hinge steam', V(5.2, 1.6, 8), 3);
  w.pipe('Hinge oil line', 5.3, 1.2, 2, 20, 0.3, 900 * WaterCp, 286, air, 2500,
    'hinge-pipe-burst', 'The oil line in the Hinge hall burst.',
    'The line has split. Oil smoke will hang here a long while. | I have written it down.', steam);
  w.rock('Hinge rock face', V(-5.9, 0, 3), V(-5.5, 4.5, 9), air);
  w.airScar(air, 'hinge-air', 318, 'The Hinge hall was heated past bearing.', 'The hall is hot as a forge. | I have written it down.');

  // Dead machines, rusted where they stand.
  w.box('Lathe', V(2, 0, 12), V(4.5, 1.2, 13.2), 'rust');
  w.box('Press', V(-4.5, 0, 13), V(-2.5, 2.6, 15), 'rust');
  w.roomLamp('Hinge lamp 1', 5, ceil);
  w.roomLamp('Hinge lamp 2', 16, ceil);

  w.voice('Iron halls', V(-W, 0, z0), V(W, ceil, 7),
    'ātmānaṃ rathinaṃ viddhi śarīraṃ ratham eva tu',
    'Know the self as the rider, and the body as the chariot. | ' +
    'These are the iron halls. The old machines gave themselves to the air here, one breath at a time. | ' +
    'Rust is iron that married the air. Hold R, and your engine may ask for it back. | It will cost you heat. Everything does.');
  return air;
}

function bolt(w) {
  const z0 = 22, z1 = 46, ceil = 7;
  const air = w.room('Bolt hall', z0, z1, -3, ceil);
  w.floor('Bolt floor', z0, z1);
  w.wallZ('Bolt -> Test', z1, -3, ceil, DOOR);

  // Geothermal sump: 3 t of 45 C water in a waist-high tank. Plenty of heat, if you can carry it.
  const sumpKg = 3000;
  w.box('Sump wall N', V(1.5, 0, 33.8), V(5.6, 1.1, 34), 'steel');
  w.box('Sump wall S', V(1.5, 0, 27), V(5.6, 1.1, 27.2), 'steel');
  w.box('Sump wall W', V(1.5, 0, 27.2), V(1.7, 1.1, 33.8), 'steel');
  const sump = w.node('Warm sump', sumpKg * WaterCp, 318, sumpKg);
  w.box('Warm sump', V(1.7, 0.1, 27.2), V(5.6, 0.95, 33.8), 'water', false, { aim: true, node: sump, vis: { base: [0.2, 0.28, 0.26, 0.75] } });
  w.link(sump, air, 2000);

  // The flange: 600 kg of steel, seized. ~170 K of heating (~50 MJ) and it expands free. It slides with the door.
  const door = w.door('Flange door', z1);
  const flange = w.flange('Seized flange', V(-1.9, -0.1, z1 - 0.7), V(1.9, 3.6, z1 - 0.25), 600, air, door.offset);
  w.gate('Flange gate', door, 'The steel has grown by three millimetres. It is enough. Go.', { mustBeHot: [flange], hotKelvin: 450 });

  const smoke = [0, 1, 2].map((i) => {
    const b = w.box('Paint smoke ' + i, V(-2.5 + i * 1.5, 3.5 + i * 0.4, z1 - 3 - i), V(-0.5 + i * 1.5, 5.5 + i * 0.4, z1 - 1 - i), 'smoke', false);
    b.active = false;
    return b;
  });
  w.scar('bolt-flange-scorched', flange, 700, 'The flange in the Bolt hall was driven to a red heat; its paint burned.',
    'Too much. The paint burns, and the smoke will hang here for years. I have written it down.', smoke, [], { sound: 'hiss' });

  w.rock('Bolt rock face', V(-5.9, 0, 24), V(-5.5, 4.5, 30), air);
  w.airScar(air, 'bolt-air', 318, 'The Bolt hall was heated past bearing.', 'The hall will hold this heat a long time. | I have written it down.');
  w.roomLamp('Bolt lamp 1', 28, ceil);
  w.roomLamp('Bolt lamp 2', 40, ceil);
  w.voice('Bolt', V(-W, 0, z0), V(W, ceil, 26), null,
    'The bolts on this door have not turned in eleven years. | Steel grows when it is warm. Give it warmth, and it will let go. | The sump is warm. Carry its heat to the steel.');
  return air;
}

function secondTest(w) {
  const z0 = 46, z1 = 74, ceil = 7;
  const air = w.room('Second Test', z0, z1, -3, ceil, { leftHole: rect(58, 1, 6, 2.5) });
  w.floor('Test floor', z0, z1);
  w.wallZ('Test -> Altar', z1, -3, 8, DOOR);

  // 40 kg lock bar: 206 MJ into iron, ~138 MJ of waste. The flange wants ~50 MJ of it.
  const door = w.door('Test lock door', z1);
  const lockBar = w.rustBox('Lock bar', V(-2.4, 1.4, z1 - 0.9), V(2.4, 1.9, z1 - 0.6), 40, 'The bar is iron again.', door.offset);
  const flange = w.flange('Second flange', V(-1.9, -0.1, z1 - 0.55), V(1.9, 3.6, z1 - 0.25), 600, air, door.offset);
  w.gate('Test lock gate', door, 'Iron, and heat, and patience. Come.', { mustBeRestored: [lockBar], mustBeHot: [flange], hotKelvin: 450 });

  const archiveLamp = w.sideRoom('Drawing office', true, 58, 64, rgb(1, 0.8, 0.6), 350);
  const { intact, cracked } = w.window('Drawing office glass', true, 58, 64, 1, 3.5);
  const steam = w.steam('Test steam', V(5.2, 1.6, 60), 4);
  w.pipe('Test oil line', 5.3, 1.2, 47, 72, 0.3, 600 * WaterCp, 288, air, 2000,
    'lauha-pipe-burst', 'The oil line in the Second Test burst; the drawing office went dark.',
    'The line is gone, and the drawing office with it. | That, too, is written.', steam, [archiveLamp]);
  w.rock('Test rock face', V(5.5, 0, 48), V(5.9, 4.5, 54), air);
  w.airScar(air, 'lauha-test-air', 318, 'The Second Test was heated until the drawing office glass cracked.',
    'The glass has cracked. The drawings behind it were yours. | I have written it down.', cracked, intact);

  w.roomLamp('Test lamp 1', 50, ceil);
  w.roomLamp('Test lamp 2', 62, ceil, 600, false);
  w.roomLamp('Test lamp 3', 70, ceil);
  w.voice('Second Test', V(-W, 0, z0), V(W, ceil, 50), null,
    'The second test. | Here, what one task throws away, another task needs. | Look at what you waste before you waste it.');
  return air;
}

// ═════════════════ Stanza III · Vayu (air): the stack effect ═════════════════
export function buildVayu() {
  const w = new World('vayu', { title: 'III  ·  VAYU', subtitle: 'air', light: rgb(1, 0.88, 0.68), fog: rgb(0.7, 0.68, 0.64), fogDistance: 22, sa: 155.56 });
  // The sky above the shafts: 35 C and enormous. Heat sent here does not come back.
  const sky = w.node('Sky', 1e9, 308);
  w.scar('vayu-sky', sky, 308.4, 'Nachiket sent more than 400 MJ of warmth up the Vayu shafts into the sky.',
    'That warmth has gone up into the sky. It will not come back down to you. This is how it was done before: a little at a time, by everyone. I have written it down.', [], [], { sound: 'hiss' });

  const r1 = flue(w, sky), r2 = ashStair(w, sky), r3 = thirdTest(w, sky);
  const r4 = w.altarRoom(76, 86, 3,
    'aṇor aṇīyān mahato mahīyān',
    'Smaller than the smallest, greater than the greatest.',
    'The third boon is the truth. Read it.',
    'LEDGER · PAGE III — Incident log, year 31 of the Veil. Delivery fleet grounded by the war. Aerosol depth halved in fourteen months. ' +
    'Global mean +1.9 C in four years. The engineer who wrote the dispersal model asked to be forgotten. Request granted: NACHIKET.',
    'III  ·  VAYU', 'end of the third stanza');
  w.link(r1, r2, 4000); w.link(r2, r3, 2500); w.link(r3, r4, 2500);
  return w;
}

function flue(w, sky) {
  const z0 = 0, z1 = 22, ceil = 5;
  const air = w.room('Flue hall', z0, z1, -3, ceil, { ceilingHole: rect(1.75, 12.75, 2.5, 2.5) });
  w.floor('Flue floor', z0, z1);
  w.wallZ('Flue back wall', z0, -3, ceil, null);
  w.wallZ('Flue -> Ash', z1, -3, 9, DOOR);
  // Warm the shaft: ~32 K above the room gives ~30 Pa on a 24 m column, enough to lift the door.
  const shaft = w.shaft('Flue shaft', 3, 14, 2.5, 24, ceil, air, sky);
  const door = w.door('Draught door', z1);
  w.gate('Draught gate', door, 'Do you hear it? The shaft is breathing. The door lifts on its breath.', { draughtShaft: shaft, draughtPa: 30 });

  const tank = w.node('Cold tank', 2000 * WaterCp, 284, 0);
  w.box('Cold tank', V(-5.5, 0, 15), V(-3.5, 1.6, 19), 'steel', true, { node: tank, vis: { base: [0.42, 0.43, 0.45, 1] } });
  w.link(tank, air, 1000);

  w.rock('Flue rock face', V(-5.9, 0, 3), V(-5.5, 4, 9), air);
  w.airScar(air, 'flue-air', 318, 'The Flue hall was heated past bearing.', 'Too warm to breathe. | I have written it down.');
  w.roomLamp('Flue lamp 1', 5, ceil, 800);
  w.roomLamp('Flue lamp 2', 18, ceil, 800);
  w.voice('Air halls', V(-W, 0, z0), V(W, ceil, 7),
    'vāyur yathaiko bhuvanaṃ praviṣṭo rūpaṃ rūpaṃ pratirūpo babhūva',
    'As the one air, entering the world, takes the shape of every shape. | These are the air halls. Above us, the surface. | ' +
    'Warm air rises; a warm shaft pulls. Give the shaft warmth, and it will draw. | Take the warmth from wherever you like. The sky will not complain. It never has.');
  return air;
}

function ashStair(w, sky) {
  const z0 = 22, z1 = 44, ceil = 9;
  const air = w.room('Ash Stair', z0, z1, -3, ceil, { ceilingHole: rect(1.75, 25.75, 2.5, 2.5) });
  w.floor('Ash floor', z0, z1);
  w.wallZ('Ash -> Test (tunnel)', z1, -3, ceil, rect(-1.5, 4, 3, 3.2));
  for (let i = 1; i <= 16; i++) w.box(`Ash stair ${i}`, V(-1.5, 0, 30 + 0.35 * (i - 1)), V(1.5, 0.25 * i, 30 + 0.35 * i), 'concrete');
  w.box('Landing', V(-W, 0, 35.6), V(W, 4, z1), 'concrete');

  // The drift: a heap on the landing, in front of the tunnel. A strong draught carries it up and away.
  const pile = w.box('Ash drift', V(-W, 4, 40), V(W, 6.8, z1), 'ash', true, { dynamic: true });
  const shaft = w.shaft('Ash shaft', 3, 27, 2.5, 30, ceil, air, sky);
  w.ash.push({ shaft, clearsAbovePa: 25, secondsToClear: 12, box: pile, height: 2.8, cleared: 0, flag: 'vayu/ash/Ash drift', clearedLine: 'The ash has gone up the shaft, back to the sky it fell from.' });

  w.rock('Ash rock face', V(5.5, 0, 36), V(5.9, 4, 43), air);
  w.airScar(air, 'ash-air', 318, 'The Ash Stair was heated past bearing.', 'The stairwell is an oven now. | I have written it down.');
  w.roomLamp('Ash lamp 1', 25, ceil, 900);
  w.lamp('Ash landing lamp', V(0, 7.6, 40), w.look.light, 700, 12, true);
  w.voice('Ash', V(-W, 0, z0), V(W, ceil, 27), null,
    'Ash. It fell for three years after the Veil failed. | The shaft above the stair still draws, if you warm it, and keep it warm.');
  return air;
}

function thirdTest(w, sky) {
  const z0 = 44, z1 = 76, ceil = 8;
  const air = w.room('Third Test', z0, z1, -3, ceil, { rightHole: rect(62, 1, 6, 2.5), ceilingHole: rect(-4.25, 66.75, 2.5, 2.5) });
  w.wallZ('Third -> Altar', z1, -3, 8, DOOR);
  w.box('Tunnel platform', V(-W, 0, z0), V(W, 4, 46), 'concrete');
  for (let i = 1; i <= 16; i++) w.box(`Descent ${i}`, V(-1.5, 0, 46 + 0.3 * (i - 1)), V(1.5, 4 - 0.25 * i + 0.25, 46 + 0.3 * i), 'concrete');
  w.floor('Third floor', z0, z1);

  const { seal: sealNode, door } = w.sealDoor('Third', z1, air);
  const lockBar = w.rustBox('Third lock bar', V(-2.4, 1.4, z1 - 0.95), V(2.4, 1.9, z1 - 0.65), 30, 'Iron again.', door.offset);
  const shaft = w.shaft('Third shaft', -3, 68, 2.5, 26, ceil, air, sky);
  w.gate('Third gate', door, 'Ice, iron and air. You have learned the whole of it. Come and be told the truth.',
    { mustBeFrozen: [sealNode], mustBeRestored: [lockBar], draughtShaft: shaft, draughtPa: 40 });

  const lamp = w.sideRoom('Signal room', false, 62, 68, rgb(0.6, 1, 0.7), 300);
  const { intact, cracked } = w.window('Signal room glass', false, 62, 68, 1, 3.5);
  const steam = w.steam('Third steam', V(5.2, 1.6, 55), 4);
  w.pipe('Third coolant pipe', 5.3, 1.2, 50, 74, 0.3, 1200 * WaterCp, 287, air, 2500,
    'vayu-pipe-burst', 'The coolant pipe in the Third Test burst; the signal room went dark.',
    'The pipe is gone, and the signal room is dark. | That, too, is written.', steam, [lamp]);
  w.rock('Third rock face', V(-5.9, 0, 50), V(-5.5, 4.5, 58), air);
  w.airScar(air, 'vayu-test-air', 318, 'The Third Test was heated until the signal room glass cracked.', 'The signal glass has cracked. | I have written it down.', cracked, intact);

  w.roomLamp('Third lamp 1', 52, ceil);
  w.roomLamp('Third lamp 2', 64, ceil, 600, false);
  w.roomLamp('Third lamp 3', 72, ceil);
  w.voice('Third Test', V(-W, 4, z0), V(W, ceil, 46), null, 'The third test. | Freeze, restore, and draw. | Above this room is the sky. After this door, you will see it.');
  return air;
}

// ═════════════════ The Surface: the fourth boon ═════════════════
const CREDITS = 'THE LAST ASCENT\n\nA game by Nachiket\n\nthermodynamics: real  ·  the engine\'s cell: the one lie\nmusic: synthesized in-house, raga Bhupali over a tanpura drone\nwords of the Katha Upanishad: public domain, ancient\ntextures and sky: Poly Haven, CC0';

export function buildSurface() {
  const w = new World('surface', { title: 'THE SURFACE', subtitle: 'the fourth boon', light: rgb(1, 0.8, 0.6), fog: rgb(0.85, 0.62, 0.45), fogDistance: 140, sky: true, sa: 130.81 });
  w.labels = [];
  // Sun through ash: low, orange, dimmed.
  w.lights.push({ name: 'Sun through ash', sun: true, euler: [14, -30, 0], color: rgb(1, 0.62, 0.38), lux: 6000, active: true, shadows: true });

  w.box('Ash plain', V(-400, -1, -200), V(400, 0, 600), 'ground');
  for (let i = 0; i < 14; i++) {
    const a = i * 1.7, r = 60 + ((i * 37) % 140);
    const p = [Math.cos(a) * r, 0, 80 + Math.sin(a) * r];
    if (Math.abs(p[0]) < 14 && p[2] < 140) p[0] += 30 * Math.sign(p[0] + 0.01);
    w.box('Dune ' + i, V(p[0] - 12, -1, p[2] - 6), V(p[0] + 12, 1.5 + (i % 3), p[2] + 6), 'ash', true, { rot: [0, i * 23, 0], shape: 'dune' });
  }
  for (let i = 0; i < 9; i++) {
    const x = (i % 2 === 0 ? -1 : 1) * (70 + i * 24), h = 25 + ((i * 13) % 45);
    w.box('Ruin ' + i, V(x - 6, 0, 180 + i * 30), V(x + 6, h, 192 + i * 30), 'concrete', true, { rot: [0, i * 11, i % 3 === 0 ? 6 : 0], shape: 'ruin' });
  }

  // The hatch Nachiket climbs out of.
  w.box('Hatch collar', V(-2.5, 0, -3), V(2.5, 1.2, -2.6), 'steel');
  w.box('Hatch lid', V(-2.2, 0, -4.2), V(2.2, 0.15, -2.8), 'steel', false, { rot: [-70, 0, 0] });

  // The gantry, out across the ash toward the ark.
  w.box('Gantry', V(-2, 0, 0), V(2, 0.4, 112), 'steel');
  w.box('Gantry rail L', V(-2.05, 0.4, 0), V(-2, 1.4, 112), 'steel');
  w.box('Gantry rail R', V(2, 0.4, 0), V(2.05, 1.4, 112), 'steel');
  w.box('Choosing platform', V(-12, 0, 112), V(12, 0.4, 128), 'steel');
  for (let i = 0; i < 6; i++) w.lamp('Gantry lamp ' + i, V(i % 2 === 0 ? -1.8 : 1.8, 2.4, 10 + i * 18), rgb(1, 0.85, 0.6), 300, 10, false);

  // The ark: a generation ship standing in its frame. Eleven thousand sleepers.
  w.box('The ark', V(-17, 5, 283), V(17, 185, 317), 'hull', true, { shape: 'capsule' });
  for (let i = 0; i < 4; i++) {
    const a = (i * Math.PI) / 2, cx = Math.cos(a) * 26, cz = 300 + Math.sin(a) * 26;
    w.box('Launch frame ' + i, V(cx - 1.5, 0, cz - 1.5), V(cx + 1.5, 200, cz + 1.5), 'steel');
  }
  for (let i = 0; i < 5; i++) w.lamp('Ark light ' + i, V(i % 2 === 0 ? -18 : 18, 30 + i * 30, 285), rgb(1, 0.95, 0.85), 40000, 120, false);

  // Hot surface air: 37 C. The surface is not cold any more.
  w.room('Surface', -10, 140, -1, 40, { startK: 310, openAir: true });

  plinth(w, 'Berth', -8, rgb(1, 0.7, 0.45), 'preyas', 'THE BERTH', '',
    'As you ask. I will take the pages back, and you will sleep. | You will wake under another sun, light and empty, and you will not know what you were. | Sleep, Nachiket. The ship is warm.',
    'PREYAS', 'the pleasant  ·  you leave in comfort and carry nothing');
  plinth(w, 'Ledger', 8, rgb(0.75, 0.85, 1), 'shreyas', 'THE LEDGER', '',
    'Then the ark carries the record. All of it, your name in it. | Your berth goes to a child from the lower levels. You stay, the ledger\'s last witness. | Someone always pays. This time, you chose who.',
    'SHREYAS', 'the good  ·  the record travels; the witness stays');

  w.voice('First sky', V(-6, 0, -2), V(6, 6, 8), null,
    'This is the sky you hid. | Thirty-seven degrees, at dawn, in what was winter. | The ark leaves within the hour, with eleven thousand sleepers. Their grandchildren may arrive. They will not.');
  w.voice('The asking', V(-6, 0, 96), V(6, 6, 110), 'anyac chreyo \'nyad utaiva preyas',
    'The good is one thing. The pleasant is another. | Three boons I gave. The fourth is not mine to give. You must ask for it. | One berth is yours. Or the record is. Walk into the light of the one you ask for.');

  w.spawn = V(0, 0.45, 1);
  return w;
}

function plinth(w, name, x, color, choice, label, sanskrit, lines, title, subtitle) {
  w.box(name + ' plinth', V(x - 1, 0.4, 121), V(x + 1, 1.6, 123), 'stone');
  w.lamp(name + ' light', V(x, 9, 122), color, 9000, 16, true, true);
  w.box(name + ' sign', V(x - 1.2, 1.6, 121.9), V(x + 1.2, 2.2, 122.1), name === 'Berth' ? 'rubber' : 'stone');
  w.labels.push({ text: label, pos: V(x, 2.6, 121.8), color });
  w.zone(V(x - 2.5, 0, 118), V(x + 2.5, 4, 124), () => {
    if (w.chosen) return;
    w.chosen = true;
    Ledger.setEnding(choice);
    bus.phrase();
    sayLines(lines, sanskrit || null);
    const scars = Ledger.scarNotes.length;
    say(scars === 0 ? 'Your ledger is clean. I did not think I would write that of you.'
      : `The ledger holds ${scars} ${scars === 1 ? 'scar' : 'scars'} of your making. They go where the record goes.`);
    whenQuiet(() => {
      bus.title(title, subtitle, 9);
      bus.fadeOutThen(9, () => { bus.credits(CREDITS, 14); bus.fadeOutThen(14, () => bus.toTitle()); });
    });
  });
}
