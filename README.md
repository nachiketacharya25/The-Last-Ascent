# The Fourth Boon

*Nothing is free. Someone always pays.*

The Fourth Boon is a first-person puzzle ascent through the bunkers of a ruined Earth. You carry a hand-held **Maxwell's demon**, which pulls heat out of one place and pushes it into another. Every miracle it performs leaves heat behind, and you choose where to dump it. A record-keeping AI, **CHITRAGUPT**, watches what you do and judges whether you deserve the last ship off the planet.

The story is framed by the Katha Upanishad: Nachiketa and the boons he is granted by Yama.

**Watch the trailer:** [the_fourth_boon.mp4](the_fourth_boon.mp4)
**▶ Play it in your browser:** https://nachiketacharya25.github.io/the-fourth-boon-web/ (or download [web/dist/TheFourthBoon.html](web/dist/TheFourthBoon.html), one self-contained file)

## Design pillars

1. **Real science, one lie.** Everything follows real thermodynamics except the device's energy density.
2. **Consequence, not failure.** There are no deaths and no reloads. Mistakes scar the world permanently, and the ledger remembers them.
3. **Poetic, not loud.** Long silences, minimal UI, decay drawn as beauty.
4. **The mechanic teaches the theme.** There are no lectures.

## Controls

| Key | Action |
|---|---|
| W A S D | Walk |
| Arrow keys, a trackpad drag or a locked mouse | Look |
| Space | Climb |
| Hold Q (or left mouse) | Draw heat in |
| Hold E (or right mouse) | Release heat |
| Hold R | Restore rust to iron (after the first boon) |
| Tab | Open the ledger |
| I / F1 | Instruments |
| Esc | Release the mouse |

## How it's built

The game runs in the browser on **three.js**, bundled with **esbuild** into a single HTML file with every texture and the sky inlined.

```
web/src/thermal.js   the thermal simulation in SI units (joules, kelvin, kilograms), with latent heat for ice.
                     Ported line for line from the Unity gray-box prototype.
web/src/engine.js    the demon engine: drawing, releasing and restoring heat
web/src/ledger.js    CHITRAGUPT's record of the scars you leave
web/src/stanzas.js   the chambers (Hima, Lauha, Vayu, Surface)
web/src/world.js, render.js, player.js, audio.js, voice.js, main.js
web/assets/          PBR textures and an HDR sky (CC0, from Poly Haven)
```

```bash
cd web
npm install
npm run build   # writes dist/TheFourthBoon.html
npm test        # thermal self-check plus a scripted, scar-free solve of every chamber
```

The full design bible (world, characters, mechanic, failure model, art and audio direction, and the roadmap) is in [THE_FOURTH_BOON_GUIDE.md](THE_FOURTH_BOON_GUIDE.md).
