# Echo Chamber

Invisible systems game for the DESDJ course (ISEP, master's), D3.1 final prototype. On your first day at a Porto tech company you choose what each neighbour sees on their phone, from a basement desk: a tablet, a "Who is who" board and an old monitor showing everyone's feed. The boss only wants time in the app. What hooks people is what closes them off, angers them and pulls them apart, and you only find out when you open the blinds.

Group: 1201716 Miguel Póvoas, 1211008 Guilherme Melo.

## Deliverables

Everything for the final delivery is in [`Deliverables/`](Deliverables/README.md): GDD v3 (PDF), Windows and macOS builds, promo video and gameplay video.

## Project

- Unity 6000.6.1f1, URP, Input System, UI Toolkit, Unity Behavior, Unity Recorder.
- Game scene: `Assets/_Project/Scenes/Game.unity`. The neighbours' AI on its own: `Assets/_Project/Scenes/AiSandbox.unity`.
- Builds: menu `Echo Chamber/Build/...` (or `Unity -batchmode -quit -executeMethod EchoChamber.Editor.BuildScript.BuildAll`), output in `Builds/`.

## Documentation

- `docs/GDD_v3.md`: final GDD (same content as the PDF). `docs/GDD.md`: GDD v2, working document. `docs/GDD_v1.pdf`: GDD v1, delivered in 2.2.
- `docs/GDD_CHANGELOG.md`: what changed since GDD v1. `docs/DECISIONS.md`: design and implementation decisions.
- `docs/GDD_Posts.md`: the 45 posts. `docs/AI.md`: the neighbours' AI and the demo script. `docs/PrototypeSpec.md`: simulation rules.
- `docs/ScopeDocument.md`: scope document (D1). `docs/data/`: game content. `docs/screenshots/`: captures.
- `CREDITS.md`: asset origins and licences.
