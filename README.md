# Indonesia Railway Simulator

**A 3D Indonesian level-crossing guard simulator for Android — built with Unity (URP).**
Created by **AHMAD ZAIN**

You play as the guard (*penjaga perlintasan*) of a rural Indonesian railway
level crossing: watch the tracks, sound the siren, flash the warning lights,
lower the barriers, and keep the crossing safe as trains roll through — by day
and at sunset.

![Indonesia Railway Simulator — Stage 1.2](docs/screenshots/Tampilan-Tahap1.2.png)

## Screenshots

| Level crossing at sunset | CC201 locomotive up close |
| --- | --- |
| ![Sunset crossing](docs/screenshots/09-sunset-perlintasan.png) | ![CC201 close-up](docs/screenshots/10-cc201-dekat.png) |

| Guard post | Bogie running true on the rails |
| --- | --- |
| ![Guard post](docs/screenshots/11-pos-penjaga-dekat.png) | ![Bogie on rails](docs/screenshots/08-bogie-lurus-di-rel.png) |

## Stage 1.2.2 — manual barrier & siren controls

- **Tap-the-object interaction** — press the physical switch panel inside the
  guard post (barrier ON/OFF, siren ON/OFF), the barrier itself, the bench to
  sit, dirt spots to clean, the generator, and the red emergency flag
- **Two movement modes** — touch joystick or a big D-pad, switchable in the
  pause menu
- **Busy 9-track station** next to the crossing — trains arrive, stop at
  platforms, and depart past your barrier; 25 station movements per hour
- **Three train types** — CC201 passenger, KRL Commuter Line, and the long
  Babaranjang coal train (2× CC205 + 20 wagons)
- **Road traffic & NPCs** — cars, motorcycles and trucks queue at the barrier;
  pedestrians wait and cross when it is safe
- **5-minute warning** — a notification 5 minutes before each crossing train,
  plus arrival/departure reports in the pause-menu log
- **Night & rain** — starry night with station lights, optional rain with wet
  roads
- **Random power outages** — lights and signals die; start the generator, crank
  the barrier by hand, or wave the red flag to stop the train
- **Realistic track** — tidy ballast, uniform concrete sleepers, fasteners and
  polished rail heads, alignment-audited at 0.0000 m

| 9-track station | Night rain at the crossing |
| --- | --- |
| ![Station](docs/screenshots/Gambaran-122-Stasiun9Jalur.png) | ![Night rain](docs/screenshots/Gambaran-122-MalamHujan.png) |

| Guard-post switch panel | Track detail |
| --- | --- |
| ![Panel](docs/screenshots/Gambaran-122-PosPanel.png) | ![Track](docs/screenshots/Gambaran-122-RelRapi.png) |

## Features

- **First-person & third-person cameras** — walk the crossing with a touch
  joystick, drag to look around, switch views at any time
- **Working level crossing** — animated barriers on both sides, flashing red
  warning lights, bell, siren and light controls
- **CC201 diesel locomotive** with passenger coaches passing on a schedule,
  horn included; wheels and bogies are alignment-audited so the train runs
  exactly on the rails (0.0000 m deviation in the built-in `AuditRel` check)
- **Day / Sunset modes** — warm Indonesian afternoon light or a purple-orange
  sunset skybox with the guard-post lamps on
- **Graphics tiers** — Low / Medium / High / **Ultra Realistic**, with
  photo-based PBR textures, soft shadows, SSAO, reflection probes and
  filmic ACES colour grading
- **GPU performance work** — SRP Batcher, GPU Resident Drawer with GPU
  occlusion culling, GPU instancing for sleepers/ballast/vegetation, FSR 1.0
  dynamic resolution and LOD groups, so realistic visuals stay playable on
  modest Android phones
- **Standalone APK** — install, tap the icon, and you are straight in the
  game (Stage 1.2.1 boots directly into gameplay; settings live in the
  in-game pause menu). No login, no internet required

## Project status

**Stage 1.2.1 — direct-to-gameplay fix.** The app now opens straight into
gameplay (no start button), with a full runtime pause menu (graphics
presets, day/sunset, about, exit) and all menu buttons wired at runtime.
This fixes a Stage 1.2 bug where editor-wired menu buttons lost their
listeners in the Android build.

**Stage 1.2 "Photoreal" — playable APK.** The foundation is complete:
procedural Indonesian crossing world (double track, ballast, sleepers,
guard post with control panel and train timetable, crossing signs, houses,
mountains), a walkable guard character, the full crossing interaction set,
and one scheduled CC201 train proving the loop end to end.

### Roadmap

- **Stage 2 — Train system:** CC203/CC206 locomotives, more coach types,
  timetables, engine audio
- **Stage 3 — Guard system:** CCTV, safety scoring, incident events
- **Stage 4 — Open world:** road traffic, settlements, a station, NPCs
- **Stage 5 — Finishing:** weather, missions, optimisation, release build

## Tech

- Unity 6 with Universal Render Pipeline (URP)
- Procedural world generation and photo-based PBR materials
- Android (ARM64), landscape 1280×720

## Repository layout

- `Assets/Scripts/` — gameplay: player, cameras, crossing controller, train
  controller (with rail-alignment audit), day/sunset manager, graphics
  settings, HUD and menus
- `Assets/Editor/` — world builder, scene setup, render checks, APK build
- `docs/screenshots/` — renders from the current build

> Note: this repository contains the game's source scripts and editor
> tooling. Generated scene/texture assets from the full Unity project are
> not included yet; the world is rebuilt procedurally by the editor tools.

## License

MIT — see [LICENSE](LICENSE).

---

*Indonesia Railway Simulator — Created by AHMAD ZAIN. "Kereta Api, Budaya
Kita, Kebanggaan Indonesia" (Railways: our culture, Indonesia's pride).*
