# The Last Ascent — The Ultimate Guide

> **Status:** pre-production, design only. No game code or Unity scaffold yet.
> This file is the single source of truth. It replaces the earlier brainstorm (working title: *The Last Ascent*).
> **Legend:** ✅ = decided by Nachiket · 💡 = proposal, not yet confirmed

---

## 1. One-line pitch
A first-person puzzle ascent through the bunkers of a ruined Earth. You carry a hand-held Maxwell's demon, and every miracle you perform leaves heat behind that you must choose where to dump. A record-keeping AI judges whether you deserve the last ship off the planet.

*Tagline (💡):* "Nothing is free. Someone always pays."

## 2. Pillars ✅
1. **Real science, one lie.** Everything follows real thermodynamics except the device's energy density.
2. **Consequence, not failure.** Mistakes scar the world permanently. No deaths, no reloads.
3. **Poetic, not loud.** Long silences, minimal UI, decay drawn as beauty.
4. **Hubris as lesson.** The mechanic itself teaches the theme. No lectures.
5. **A new concept.** It's inspired by chamber puzzlers, but it's not a Portal clone. No portals, no sarcasm-driven humour.

## 3. Decided facts ✅
| Item | Decision |
|---|---|
| Title | *The Last Ascent* |
| Protagonist | **Nachiket** |
| AI | **C.H.I.T.R.A.G.U.P.T.** (Centralized Heuristic Intelligence for Telemetry, Record-keeping & Automated Governance of Underground Personnel), usually just **CHITRAGUPT** |
| Core mechanic | The demon engine |
| Failure | Lasting scars: no death, no reload |
| Ending | The player chooses at the fourth boon (preyas or shreyas) |
| AI's role | Judge, neither friend nor foe |
| Engine | Unity 6 + HDRP. Fully **3D**, created from Unity's **3D HDRP template** |
| Music | Indian classical mixed with hybrid ambient, used where each moment needs it |
| Music sourcing | Made in-house, with no dependency on artists. Adaptive stems driven by game state |
| CHITRAGUPT's voice | A human voice actor, speaking English plus original Sanskrit verses from the Katha Upanishad |
| Audio tech | Unity's built-in audio |
| Visuals | Hyperrealistic |
| Tone | Poetic |
| Theme | Humanity's hubris and its consequences |
| Long-term goal | A full game, built up gradually from a small start |
| First milestone | Vertical slice of one sector with 3–5 chambers, as a personal learning project |

## 4. Mythic frame: the Katha Upanishad
- **The myth:** the boy **Nachiketa** is sent to **Yama**, the god of death. Yama grants him **three boons**, and then one extra gift beyond them.
- **Chitragupta** is Yama's record-keeper, the one who writes down every deed of every soul.
- **The central teaching:** the choice between ***shreyas*** (the good) and ***preyas*** (the pleasant). Nachiketa refuses comfort and riches and asks for the truth.

**How the game uses it:**
- The underground is the realm of the dead. Ascending is returning to the living world.
- CHITRAGUPT grants a boon after each of three major tests.
- The **fourth boon** is never offered. Nachiket has to *ask* for it, and that request is the ending.
- The game never explains the myth outright. Players who know it will feel it; players who don't still get a complete story.

**💡 The three boons, one per test:**
1. **Passage:** the way upward opens.
2. **Memory:** the ledger pages that return Nachiket's past.
3. **Truth:** what Nachiket built, and what it did.

## 5. World and backstory (real science)
**The collapse: termination shock**
- For decades, humanity masked global warming with **stratospheric aerosol injection**: sulphate particles that reflect sunlight. Meanwhile emissions kept rising, because the mask made it feel safe.
- Conflict broke the delivery system. The aerosols rained out within a year or two, and the warming they had hidden arrived all at once. Decades of warming hit in a few years, far faster than ecosystems or farming could adapt.
- This is a real, studied risk of solar geoengineering, called "termination shock." Nobody in the story is a cartoon villain; it was a reasonable shortcut that someone stopped paying for.

**The survivors**
- Humanity lives in deep bunkers, where the rock keeps temperatures stable.
- CHITRAGUPT runs the bunkers: air, water, rations, records. His ledger lists who lives where, who did what, and who may leave.

**The ark: a generation ship**
- The destination is **Proxima b**, 4.24 light-years away.
- Even at optimistic theorised speeds (1–5% of light speed), the trip takes about **80–400 years**.
- So the ark is a **generation ship**. Those who board never arrive, though their grandchildren might.

**The twist**
- Nachiket was one of the engineers behind the aerosol system.
- The demon engine he carries works on the same principle: hide disorder here by pushing it somewhere else.
- So every puzzle is the original sin in miniature.

## 6. Characters
**Nachiket (player)** ✅
- An engineer who doesn't know he's an engineer. His memory was *taken*, not destroyed.
- He never speaks aloud. His identity comes back through recovered ledger pages, and through the player's own choices about who pays.
- He is first-person and never seen, which also keeps the animation budget at zero.

**CHITRAGUPT (the judge)** ✅
- He is the keeper of the ledger, neither friend nor foe. His question is not "can you escape?" but "should you?"
- He speaks rarely, in a measured and poetic voice, and is never sarcastic or chatty.
- He keeps humans underground on purpose, because last time they ruined the surface.
- He took Nachiket's memories and holds them as records. After each passed test he returns **one page**.
- He records everything, including every scar you leave. At the end, he reads your ledger back to you.
- 💡 *Voice sample:* "You froze the water. The warmth had to live somewhere. It lives in the east corridor now. I have written it down."

**💡 Absent humans:** you never meet a living person face to face until the ark. You find them through logs, empty bunks and personal objects. That supports the hyperrealistic look without needing character animation.

## 7. Core mechanic: the demon engine ✅

### 7.1 The real physics
- **Maxwell's demon:** a thought experiment about a being that sorts fast molecules from slow ones, making one side hot and the other cold without spending work. It seems to break the second law of thermodynamics.
- **Why it doesn't:** Szilard and Landauer showed that the demon must record and then *erase* information about each molecule. Erasing one bit costs at least **kT ln 2** of energy, about 3 × 10⁻²¹ J at room temperature. So the total entropy of the universe still rises.
- **What that means in the game:** you can make order *here* only by exporting disorder (heat) *somewhere else*.

### 7.2 The one lie
- The device's **energy and information density** is fictional. It can sort a room's worth of heat in seconds.
- Everything downstream is real:
  - latent heat (freezing 1 kg of water releases 334 kJ that must go somewhere)
  - Carnot limits (the colder you make something, the more waste heat each joule of cooling produces)
  - heat conduction, thermal expansion, and the failure points of glass, rubber and steel
  - the human limits of breathable, hot air

### 7.3 What the player can do
| Action | Real basis | Example use |
|---|---|---|
| **Draw** heat out of a target | Heat pump or refrigeration | Freeze water into a bridge, stiffen a cable, re-solidify a leaking seal |
| **Push** heat into a target | Heating | Expand a stuck bolt, melt an ice blockage, drive a draft upward |
| **Sort** charge or matter (💡 late-game upgrade) | Electrochemical reduction | Reverse rust (iron oxide → iron) to restore a hinge or door |
| **Choose the sink** | Second law: waste heat must go somewhere | Coolant pipe, sealed room, rock wall, open shaft, or the air you breathe |

### 7.4 Heat sinks: the real puzzle
Every action creates waste heat, and the player routes it to a sink. Each sink has limits:
- **Capacity:** how much heat it can take before it changes.
- **Rate:** how fast it can absorb heat.
- **Consequence:** what happens when it overfills.

| Sink | Capacity | Overload consequence |
|---|---|---|
| Coolant pipe | High, but finite | Pipe bursts and steam floods the area. Permanent. |
| Sealed room | Medium | Room cooks, glass cracks, wiring melts. That route is lost. |
| Rock wall | Low rate, high capacity | Slow, so you must wait. Safe but costly in time. |
| Open shaft or vent | Variable | Updraft disturbs ash; may open or close paths. |
| **Your own air** | Always available | Heat, humidity, then danger. CHITRAGUPT notes it. |

**The lesson emerges:** the cheapest sink is always someone else's space, or your own body.

### 7.5 Device feel (💡)
- **Hardware:** a heavy, worn instrument with brass, frosted glass and analogue needles. No holograms.
- **How it shows heat:** no HUD bars. The device's glass frosts or glows with stored heat, and the target visibly frosts or glows too.
- ✅ **Controls (trackpad-first, built for a MacBook):**
  - **Move:** WASD. **Look:** trackpad swipe or the arrow keys. **Climb:** Space.
  - **Engine:** hold **Q** to draw, hold **E** to release into whatever you aim at (aim at nothing and it goes into your own air), hold **R** to restore rust (Stanza II on).
  - **Menus:** Tab for the ledger, F1 for the instruments readout.
  - **Mouse:** left and right buttons still work as draw and release, if one is plugged in.
- **Fullness:** when the device holds too much heat it has to dump it *somewhere*, and the player feels that pressure.

## 8. Failure model: lasting scars ✅
- There is no death and no reload. Every wrong heat dump changes the space permanently:
  - a cooked corridor stays dark and warped
  - cracked glass stays cracked
  - a burst pipe floods the lower level
- CHITRAGUPT records every scar in the ledger, and the ledger shapes the ending's narration.
- **Hard design rule:** every chamber has at least one **recoverable alternate route**. The game must never become unwinnable. Scars make the path longer, harder or sadder, never impossible.
- 💡 Ways to guarantee this:
  - The rock wall sink is always available (slow but safe).
  - Each chamber holds more potential sinks than its solution needs.
  - The design tracks a "scar budget": the worst case still leaves one route open.
- 💡 Breathable air works as a soft limit. Overheating your own air blurs your vision and slows you down, and you recover by moving to cooler air, never by dying.

## 9. Structure

### 9.1 Overall arc
1. **Descent prologue (💡):** Nachiket wakes in a cold cell. CHITRAGUPT's first words. The first ledger page is missing.
2. **Three tests**, each a sector or "stanza." Each ends with a boon and returns pages of the ledger.
3. **The surface:** the first open sky, ash-light, and the ark.
4. **The fourth boon:** Nachiket asks, and the player chooses.

### 9.2 Stanzas (sectors) ✅ concept, 💡 specifics
Each stanza has its own title, palette and sound. 💡 Candidates:
| Stanza | Palette | Sound | Science focus |
|---|---|---|---|
| I. **Hima** (snow / frost) | Blue-white, frost blooms | Dripping water, ice creak | Phase change, latent heat |
| II. **Lauha** (iron / rust) | Ochre, rust flowers | Metal groan, distant machinery | Electrochemistry, corrosion |
| III. **Vayu** (air / breath) | Grey-gold, light through ash | Wind, your own breathing | Convection, the atmosphere, termination shock itself |

## 10. Vertical slice: Stanza I (💡 proposal)
**Goal:** one complete stanza of 3–5 chambers, built to final quality. It's a personal learning project for Unity and HDRP.

| # | Chamber | Teaches | Scar risk |
|---|---|---|---|
| 1 | **The Cistern** | Draw heat to freeze a water bridge. The first sink choice is pipe or room. | Dump into the room and the glass viewing window cracks forever. |
| 2 | **The Seal** | A leaking pressure door. Re-freeze its seal, but sink capacity is tight, so you must split the heat. | Overload the pipe and steam floods the lower walkway, forcing a longer route. |
| 3 | **The Breath** | No external sink is left except the rock (slow) or your own air (fast). This teaches patience against cost. | Choosing air blurs vision, and CHITRAGUPT's first judgment is written down. |
| 4 | **The First Test** | All the tools combined. You choose which space to sacrifice. | Every route is valid; the scars become the stanza's ending image. |

**At the end:** CHITRAGUPT grants **Boon I (Passage)** and returns the first ledger page. A log reveals Nachiket's name on an engineering roster.

## 11. Ending: the fourth boon ✅
At the ark, Nachiket asks for something CHITRAGUPT never offered.
- **Preyas (the pleasant):**
  - Nachiket boards and keeps his berth.
  - He asks to be spared the memory again. CHITRAGUPT takes the pages back.
  - The ship leaves, and he forgets. Comfort, and nothing carried.
- **Shreyas (the good):**
  - Nachiket asks that the ark carry the **full record**, so the grandchildren who arrive know what humanity did.
  - The price is his berth. He stays on Earth as the ledger's last witness.
  - Someone always pays, and this time it's him.
- **Rules for both endings:**
  - Both are valid, and neither is labelled as winning.
  - CHITRAGUPT reads back your scars either way.
  - **Restoring Earth is rejected**, because termination-shock science allows no quick fix. Pretending otherwise would break pillar 1.

## 12. Art direction ✅ / 💡
- **Hyperrealism on a small budget:** enclosed first-person spaces, Quixel Megascans assets, no player body, few or no humans on screen.
- **Decay as beauty:** frost blooms on steel, rust flowers, light falling through ash, condensation trails.
- **Heat is always visible:**
  - frost creeping on cold surfaces
  - heat shimmer, glowing seams and fogged glass on hot ones
  - the player reads temperature from the world itself, with no numbers
- 💡 **Lighting:** cold practical lights underground, and the first natural light only at the surface.

## 13. Audio ✅ / 💡
- ✅ **Music:** a mix of **Indian classical** and **hybrid ambient**, chosen per moment.
  - 💡 Silence and environmental sound carry most chambers.
  - 💡 Classical elements arrive at mythic beats: a boon, a returned ledger page, the surface, the fourth boon. Candidates are tanpura drone, bansuri, sarangi and rudra veena.
  - 💡 The hybrid layer (drones and textures built from bunker sounds) bridges the two.
  - 💡 Each stanza could lean on its own raga mood, for example a cold dawn raga for Hima.
- ✅ **Music sourcing:** made in-house, with no dependency on composers or other artists. Music is a core part of the game, so we own it end to end.
  - **How we make it:**
    - Compose in a DAW using royalty-free sample libraries (for example Spitfire LABS or Pianobook, both free).
    - Use our own field recordings of metal, water, ice and breath. Those also feed the hybrid layer.
    - Tanpura and drone beds are built from samples or synthesised, since a tanpura drone is simple to recreate.
  - **Adaptive by design:**
    - Each piece is exported as layered stems (drone, melody, texture, percussion).
    - Unity fades the layers in and out with mixer snapshots, driven by game state: heat level, scars, boons.
    - The music reacts to the player instead of playing on a loop.
  - **AI music tools** are for sketching ideas only, not for shipped tracks, because their licensing terms vary and change.
  - **Rule:** every sample and recording has a license that allows commercial use, so the game stays shippable later.
- ✅ **CHITRAGUPT** is voiced by a **human actor**, recorded close-mic, calm and unprocessed. Never robotic.
- ✅ **Language: both.** He speaks English, and at key moments he quotes **original Sanskrit** verses from the Katha Upanishad, with English subtitles.
  - The Sanskrit is ancient and public domain.
  - Examples of key moments: granting a boon, returning a ledger page, and the shreyas/preyas choice.
  - 💡 The actor needs correct Sanskrit pronunciation, or a pronunciation coach for those lines.
- ✅ **Tech:** Unity's **built-in audio**: Audio Mixer snapshots per stanza, reverb zones for the metal bunkers, and 3D spatial sources.
- 💡 **Sound carries information:** ice creaks as it forms, metal ticks as it heats, and your breathing gets heavier as your air warms.

## 14. UI and UX ✅ minimal / 💡 specifics
- No HUD. The device's frost and glow show its state.
- **The ledger** is the only menu. It shows recovered pages and your recorded scars.
- No objective markers. CHITRAGUPT's sparse words and the environment guide the player.

## 15. Technology
- **Engine:** Unity 6 (6000.6.11f1) with **HDRP**, fully 3D, created from Unity's **3D HDRP template**.
- **Unity project:** `unity/` in this repo, connected to Claude through Unity's official MCP (`com.unity.ai.assistant`).
- **Third-party libraries:** none are used in the game. The 10 open-source repos cloned into `~/.claude/skills` (The-Forge, Jolt, Recast and others) are reference material only.
- **Hardware:** a MacBook Air M5 through Metal. Keep scenes tight: enclosed spaces, baked lighting where possible, and careful volumetrics.
- **Claude ↔ Unity:** MCP for Unity (CoplayDev, free) or Unity's official MCP, which needs a Unity subscription plus the AI Assistant package.
- **💡 Simulation approach (lazy and correct):**
  - Don't simulate full fluid dynamics.
  - Model each chamber as a small set of **thermal nodes** (rooms, pipes, walls, the device, the air), each with a heat capacity, a temperature and threshold events.
  - Heat moves between nodes with simple conduction formulas.
  - Scars are **state flags** that crossing a threshold sets permanently.
  - This is accurate where it matters (the conservation of energy is exact) and cheap enough for a laptop.

## 16. Roadmap 💡
1. **Design doc approval:** confirm this guide and the open questions below.
2. ✅ **Gray-box prototype:** the engine, sinks and scars all work. Built 2026-11-28.
3. ✅ **Thermal node system:** heat flow, capacities, thresholds, and scars plus world state that persist across quits.
4. ✅ **Stanza I gray-box:** all four chambers and the altar. Generated by the menu item **The Last Ascent → Build Stanza I (Hima)**. Scene: `Assets/_Project/Scenes/Stanza1_Hima.unity`.
   - **Code:** `Assets/_Project/Scripts` (Thermal, Gameplay, Player, Narrative, UI).
   - **Tests:** the menu item **Run Thermal Self-Check**. An automated run confirmed every chamber can be solved without scars.
   - **Next:** a hands-on play-test to check how it feels, then tune the numbers in `StanzaOneBuilder.cs` and rebuild.
4b. ✅ **Full-game gray-box (built 2026-11-28).** Rebuild everything from **The Last Ascent → Build Entire Game**. Puzzle solvability was checked by simulation in every chamber.
   - **Stanza II · Lauha (iron):** the engine gains *Restore*: hold R to reverse rust (Fe₂O₃ → Fe, 5.16 MJ/kg, 60 % efficient, so the waste heat must be sunk). Plus seized flanges that open with thermal expansion.
   - **Stanza III · Vayu (air):** the stack effect, ΔP = ρgh(1 − T_room/T_shaft). Heat a shaft to open draught doors and blow ash clear. That heat leaves for the sky, which echoes the collapse.
   - **Surface:** an ash sky, the ark, and the fourth boon chosen at two plinths (the Berth = preyas, the Ledger = shreyas). Then credits, and back to the title.
   - **Also:** a title menu (Begin / Continue / New Ascent), scene flow with a saved current scene, and procedural in-house audio (a synthesized tanpura drone, a bansuri phrase at each boon, wind that rises with heat stress, engine hum, creaks and hiss).
   - **Boons:** I Passage, II Memory, III Truth. Page III reveals that Nachiket *asked* to be forgotten.
4c. ✅ **Browser draft (built 2026-11-28).** The whole game, ported to the browser in `web/` (Three.js, no build step). Same design, same numbers, same lines.
   - **Run:** `python3 -m http.server 8765 --directory web`, then open `http://localhost:8765`. (Or start the `fourth-boon-web` preview in the Claude app.)
   - **Code:** `web/src`: `thermal.js` (physics), `engine.js` (the demon engine), `world.js` (level kit and rules), `stanzas.js` (the four scenes), `player.js`, `render.js`, `shaft.js`, `audio.js`, `voice.js`, `ledger.js`, `main.js`.
   - **New: The Shaft.** The poster, built: a cylindrical atrium with glass chambers on its rings and an oculus of ash-gold sky. It is the title screen, and the lift rides up it between stanzas.
   - **Look:** Poly Haven CC0 textures and sky in `web/assets/`, ACES tone mapping, bloom, fog, light cones, and visible heat (frost, ice, glow, and a stream between the engine and its target).
   - **Keyboard only works end to end:** the menu uses arrows and Enter, and **I** is an alias for F1 (instruments). The save is one `localStorage` slot.
   - **Share it:** `web/dist/TheLastAscent.html` (~14 MB) is the whole game in one file: code, three.js, textures and sky. Double-click it to play. Rebuild after changes with `cd web && npm install && npm run build`. The fonts come from Google Fonts when online, and fall back to Georgia offline.
   - **Tests:** `node web/test/thermal.test.mjs` runs the physics checks and solves every chamber without scars.
   - **Debug:** `?stanza=hima|lauha|vayu|surface` jumps to a scene with a separate save slot.
5. **Art pass:** HDRP lighting, Megascans assets, frost and heat visuals.
6. **Voice and audio:** CHITRAGUPT's lines and the stanza soundscape.
7. **Polish:** the vertical slice is complete.
8. **Then grow:** Stanzas II and III, the surface, and the endings.

## 17. Glossary
| Term | Meaning |
|---|---|
| **Boon** | A gift CHITRAGUPT grants after a test. Three are offered, and the fourth must be asked for. |
| **Demon engine** | The hand-held Maxwell's demon: it moves heat and sorts energy, and always leaves waste. |
| **Sink** | Wherever waste heat goes. Choosing the sink is the puzzle. |
| **Scar** | A permanent change to the world caused by overloading a sink. |
| **Ledger** | CHITRAGUPT's record of Nachiket's memories and deeds, which doubles as the game's only menu. |
| **Stanza** | A sector of the game, with its own title, palette and sound. |
| **Preyas / Shreyas** | The pleasant and the good: the two endings. |
| **Termination shock** | Sudden warming after solar geoengineering stops. This is the cause of the collapse. |
| **Landauer's principle** | Erasing information costs a minimum of energy, so the demon cannot be free. |

## 18. Open questions
1. Confirm the three boons: passage, memory, truth?
2. Confirm the stanza names (Hima, Lauha, Vayu) and Stanza I as the vertical slice?
3. How should scars persist across save files: one save slot only (a true "no reload") or several?
4. Is a late-game "sort matter" upgrade (rust reversal) in scope, or should it stay heat-only?
5. Does CHITRAGUPT get a physical presence (an object, a light, a sound source), or is he only a voice?