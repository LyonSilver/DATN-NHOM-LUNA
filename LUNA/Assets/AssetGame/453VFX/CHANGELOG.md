# Changelog

## 1.4.0 (2026-12-14)

- **100 new effects**, growing the library from 353 to **453 effects** across
  **23 families**: 294 one-shots and 159 seamless loops, 7,866 frames per tier
  and layout. Every 1.3.0 effect is byte-identical to 1.3.0.
  - **Holy, Healing, Buffs & Support (+36):**
    - `holy` (+16): `healing-circle`, `healing-rain`, `revive-pillar`,
      `angelic-wings`, `consecrated-ground`, `cleanse-wave`, `aegis-ward`,
      `prayer-motes`, `sacred-bell-ring`, `paladin-aura`, `light-orb-heal`,
      `blessing-beam`, `smite-chain`, `radiant-burst`, `divine-shield-break`,
      `spirit-mend`.
    - `nature` (+6): `rejuvenation-vines`, `healing-spring`, `fairy-motes`,
      `herbal-poultice`, `lotus-bloom`, `barkskin-ward`.
    - `status` (+8): `invincible-shimmer`, `mana-regen`, `shielded-orbit`,
      `lifesteal-orb`, `taunt-aura`, `fortify-armor`, `stealth-cloak`,
      `reflect-barrier`.
    - `ui` (+6): `potion-drink`, `hp-restore-flash`, `mp-restore-flash`,
      `shield-gain`, `debuff-cleanse`, `revive-heart`.
  - **Dungeon Traps & Hazards (`hazards`, +24 new family):** `spike-trap-pop`,
    `poison-gas-vent`, `flame-jet-vent`, `frost-jet-vent`, `laser-tripwire`,
    `bear-trap-snap`, `sawblade-sparks`, `acid-pool-bubble`, `lava-geyser`,
    `cursed-floor-rune`, `falling-stalactite-dust`, `explosive-fuse`,
    `pressure-plate-click`, `arrow-slit-fire`, `electric-floor-pad`,
    `steam-pipe-leak`, `ice-slick-shimmer`, `tar-pit-bubble`,
    `crumbling-tile-dust`, `pendulum-whoosh`, `boulder-roll-dust`,
    `thorny-briar-snap`, `alarm-beacon`, `poison-dart-puff`.
  - **Action & Fighting Game Combat Juice (+28):**
    - `melee` (+14): `x-slash`, `blade-beam-slash`, `weapon-charge-glint`,
      `heavy-cleave`, `flurry-strikes`, `kick-arc`, `ground-uppercut-wave`,
      `dual-claw-rend`, `lance-charge-cone`, `whirlwind-cyclone-slash`,
      `backstab-flash`, `palm-strike-burst`, `pommel-stun`,
      `iaijutsu-sheathe-flash`.
    - `impacts` (+12): `perfect-parry-flash`, `guard-crush-shatter`,
      `counter-hit-burst`, `launcher-burst`, `wall-bounce-slam`,
      `floor-bounce-shock`, `armor-break-shards`, `stagger-flash`,
      `heavy-punch-ring`, `clash-sparks`, `knockout-blast`,
      `elemental-resist-plink`.
    - `telegraphs` (+2): `unblockable-flash`, `super-flash-ring`.
  - **Thin-Family & Tileable Polish (+12):** `water/healing-wave`,
    `water-prison-bubble`, `frost-mist-spray`; `lightning/overcharge-aura`,
    `emp-shock-ring`, `volt-step-trail`; `ice/cryo-crystal-ring`,
    `glacial-lance-burst`; `ambient/cherry-petals` (xy-tileable),
    `starfield-twinkle` (xy-tileable), `heat-haze` (x-tileable),
    `spores-drift` (xy-tileable).
- **Offline visual `CATALOG.html`:** bundled at the zip root so developers can
  browse all 453 effects and 207 colour variants offline from `file://`, filter
  by family or "New in 1.4", toggle Lit/Strict and Ink/Paper/Alpha, and copy
  exact sprite-sheet paths.
- **Colour variants expanded:** 207 variants across 52 effects (+64 new
  variants across 16 new effects, including druid/mana/rose/crimson healing
  palettes, fighting slashes/parries, potion colours, and hazard lasers/runes).
- **Web Studio v2 (`pvfx.deimos.studio`):** 100% typed knob coverage across all
  453 effects, projectile flight knobs (`launchFlash`, `groundShadow`, `trail`),
  catalogue-first taxonomy discovery, Pack Cart batch export, and 5 interactive
  playable miniature game demos (`/demos`, including the new Sanctuary & Traps
  demo and Parry & X-Slash in Knight Combat).

## 1.3.0 (2026-12-01)

- 100 new effects, growing the library from 253 to 353 effects across 22
  families (+4 new: `movement`, `telegraphs`, `emotes`, `crafting`), 143 colour
  variants across 36 effects, CC0 Godot 4 & Unity importers, 100% knob coverage,
  and 4 contact-frame realignments (previous 1.2 sheets archived in
  `legacy/1.2.0/`).

## 1.2.0 (2026-11-17)

- 100 new effects, for 253 in all across 18 families: 167 one-shots and 86
  seamless loops, 4,838 frames per tier and layout.

## 1.1.0 (2026-11-16)

- 52 new effects, for 153 in all across 18 families: spell sets, `scifi`,
  `ambient`, 81 colour variants of 20 effects, and 12 quality reworks (1.0
  sheets archived in `legacy/1.0.0/`).

## 1.0.0 (2026-11-03)

- Initial deterministic effect-program library: 101 effects across 16 families
  in `lit` and `strict` tiers, with `legacy/0.10.0/` preserved.
