# Progress

## ATUAL (2026-11-30): v2 no `main` com a UI e a arte do Guilherme

- **Feito:** o `main` antigo (v1) ficou na tag `v1-final`; o `ai` entrou no `main` (PR #1); o `improve` foi integrado no ramo `integrate/improve-ui` e adaptado ao v2, depois juntado ao `main`.
- **UI de ecrã (uGUI + TMP, prefabs do Guilherme):** menu principal no arranque (o dia só começa em "Novo Jogo"; recomeçar e "Voltar ao Menu" recarregam a cena), pausa no Esc à secretária (pára tempo, áudio e vídeos; esconde HUD e legendas), chamadas da Sara e do Valente nas legendas com retrato por expressão (campo `mood` em `feed_dialogue.json`), cartão do dia e resumo de fim de dia em papel (`PaperCard`), HUD com dia, hora, avisos, som e "Voltar à mesa". `ScreenHud` substitui o `FeedHud` (UI Toolkit). O LCD continua em UI Toolkit.
- **Cortiça:** na parede esquerda (posição do v1), aparece ao dia 3, com vista de zoom (`ViewId.Board`). Ainda vazia: o caderno e as notas são da Fase 2.
- **Verificado:** compila sem erros; 122 testes EditMode a passar; Play Mode com menu, cartão do dia, falas com retratos, telefone, pausa, resumo e cortiça ao dia 3 (capturas `docs/screenshots/v2_*.png`); consola sem erros novos.
- **Testar com rato no editor:** o `simulate_pointer` do MCP não chega ao `Mouse.current`; injetar com `InputSystem.QueueStateEvent` (premir numa chamada, largar noutra).
- **Conhecido:** o prefab da cortiça ainda mostra "0% percebido" e a dica do v1 ("clica nos vizinhos pela janela"); rever quando a cortiça do v2 for desenhada. O resumo diz "Dia N+1" no HUD por trás (o dia já avançou). A vista de zoom da cortiça usa a câmara do v1 e pode precisar de ajuste. Aviso antigo da fonte SF Pro no LCD.
- **Próximo:** Fase 2 (estores ao dia 3 e a rua, sinais visíveis, caderno e cortiça). O Guilherme passa a trabalhar a partir do `main`.

## ATUAL (2026-11-27): IA dos vizinhos com Unity Behavior (branch `ai`, nada commitado)

- **Painel de demonstração (2026-11-27):** a `AiSandbox.unity` mostra a IA de forma visual (`AiDebugOverlay`, UI Toolkit): ramo do graph, estados escondidos, utilidade de cada ação, decisões, rota lógica, caminho no NavMesh e contágio. Guião para o professor em `docs/AI.md` (secção 8b). Verificado em Play Mode com capturas (`docs/screenshots/ai_demo_panel.png`, `ai_behavior_graph_debug.jpg`); 122 testes a passar. **Por confirmar:** os ícones do debugger do Behavior Graph com o editor em primeiro plano (em segundo plano não se atualizaram).
- **Docs (2026-11-27):** GDD v1 entregue recuperado do `first-prototype` como `docs/GDD_v1.pdf`; versões do GDD passam a ser v1, v2 (`docs/GDD.md`) e v3 (final). Novo `docs/GDD_CHANGELOG.md` com tudo o que mudou face ao v1. Removidos 6 docs que só serviam o v1 (lista em `docs/DECISIONS.md`). README reescrito para o v2.

- **Feito:** `com.unity.behavior` 1.0.16 instalado. O ciclo de cada vizinho saiu do `GameSimulation` para `Simulation/NeighbourRoutine.cs` (C# puro). Um behavior graph (`Data/AI/NeighbourBehavior.asset`, gerado pelo menu `Echo Chamber/AI/Build Neighbour Behavior Graph`) orquestra o ciclo: andar, reagir a um post (encurta a espera), decidir pelo `UtilityBrain`, esperar. Os nós ficam em `Scripts/Game/Behavior/` e só chamam a simulação. O movimento continua no `NavMeshAgent` do `NeighbourAgent`. Explicação para o professor em `docs/AI.md`; decisões em `docs/DECISIONS.md` (2026-11-27).
- **Verificado:** compilação sem erros nem avisos novos; 122 testes EditMode a passar (105 antigos + 17 novos em `NeighbourRoutineTests` e `NeighbourGraphAssetTests`); o mesmo SHA1 de 12 corridas headless e de 3000 passos antes e depois da refatoração (comportamento igual); Play Mode na cena `AiSandbox.unity` com os 14 vizinhos a andar no NavMesh, 184 decisões pelo graph e 61 esperas encurtadas por posts em 3 dias de jogo (também com `timeScale` 5), consola sem entradas. Captura: `docs/screenshots/ai_sandbox_playmode.png`.
- **Por fazer:** a `Game.unity` v2 ainda não tem rua nem vizinhos. Quando a Fase 2 trouxer a rua (estores ao dia 3), o builder da cena tem de chamar `StreetBuilder.Build`, `NeighbourBehaviorSetup.Attach(street.agents, NeighbourGraphBuilder.Build())` e pôr um `NeighbourBehaviorDriver` no `GameManager`. Não foi feito para não mexer no `GameSceneBuilder` (branch `improve`).
- **Ficheiros partilhados alterados:** nenhum dos builders (`GameSceneBuilder`, `RoomV2Builder`) nem da UI. Alterados: `Scripts/EchoChamber.Game.asmdef` (referência a `Unity.Behavior`), `Packages/manifest.json` e `packages-lock.json` (novo pacote), `Simulation/GameSimulation.cs`, `Neighbour.cs`, `PostDelivery.cs`.
- **Conhecido:** o construtor do graph usa a API de autoria `internal` do pacote (exposta só a `Assembly-CSharp-Editor`, por isso vive em `Assets/_Project/Behavior/Editor/`); pode partir numa versão futura do pacote. Editar o graph à mão e voltar a gerá-lo perde as alterações. No Play Mode a decisão pode atrasar até um frame em relação ao modo headless. Aviso antigo por resolver: `FeedGameController.pendingFocus` não usado (ficheiro de UI, não mexido).

## ATUAL (2026-11-08): redesign v2, Fase 1 quase fechada

Estado: o **dia 1 joga-se de ponta a ponta** em `Assets/_Project/Scenes/Game.unity`. Falta o playtest com alguém externo. Nada da Fase 2 foi feito.

- **Como correr:** abrir `Game.unity` (ou menu `Echo Chamber/Build Game Scene (v2)` para a reconstruir) e Play. Clicar no LCD faz zoom, Esc volta à sala. Menus úteis: `Import Feed Content (v2)`, `Import Feed Clips`, `Run EditMode Tests` (resultado em `Logs/test-results.txt`, 105 testes a passar).
- **Feito:** simulação v2 em C# puro (`FeedSystem`, `FeedViewer`, `FeedDay`, `FeedCareer`), 47 posts (39 do jogador + 8 de fundo) com clip e texto, Central de Feeds em UI Toolkit no LCD 16:9, 11 vídeos 2D, rato lido à mão, telefone com a Sara e o Valente, fim de dia com avisos, janela com estores fechados, código v1 de apresentação removido.
- **Por fazer (Fase 2):** estores a abrir ao dia 3 e a rua com os 6 sinais ligados ao estado escondido dos vizinhos, caderno e cortiça, misturar e posts-ponte (dia 4), finais, dia 5. Calibração das metas só com playtest.
- **Conhecido:** o Game view do editor pode renderizar a meia resolução em ecrãs Retina (menu ⋮ do Game view, desmarcar "Low Resolution Aspect Ratios"). Antes de o dia começar o telemóvel em foco está preto. O simulador de rato do MCP só faz cliques simples: para testar arrastos, injetar estados de rato com `InputSystem.QueueStateEvent`.
- **Decisões:** `docs/DECISIONS.md`, entradas de 2026-11-08 (pivot, LCD, decisões da Fase 1). Plano: `PLAN.md`.
- **Referência visual:** `docs/prototypes/*.html` (só layout e animações, não fazem parte do jogo).

Tudo o que se segue é o histórico do v1 e **não descreve o jogo atual**. Os ficheiros que este histórico cita (`docs/BALANCE.md`, `docs/PROPOSAL_*.md`, `docs/DRAFT_DilemmaPosts.md`, `docs/UnityPortPlan.md`, `docs/PROMPT_ClaudeCode.md`) foram removidos a 2026-11-27 e podem ser recuperados do git (commit `d8b14ca`). O `docs/BALANCE.md` pode ser gerado de novo pelo menu `Echo Chamber/Write Balance Report`.

---

Branch (v1): `feature/unity-port`. Resume here after any interruption (also read `git log`).

## Final status (all milestones done)

| Milestone | State | Notes |
|---|---|---|
| M0 Project setup | done | folders, asmdefs, Cinemachine, glTFast, Newtonsoft, `.gitignore` |
| M1 Simulation | done | pure C# (`EchoChamber.Simulation`), 52 EditMode tests green, headless 3-day runner |
| M2 World | done | street, square, crosswalks, traffic lights, NavMesh, 14 neighbours driven by the utility AI, day/night |
| M3 Control room | done | room built by code, interactive objects, Cinemachine rig with 6 views, live CRT map |
| M4 Full turn (D2.2) | done | printer slips, stamps A/O/N, tube, lever, 26 s simulation, newspaper, HUD |
| M5 Discovery | done | click reactions to note them, cork board, perceived neighbourhood, newspaper without causes |
| M6 Full game (D3.1) | done | menu, 3 days, objectives, 5 endings, final report with chart, tutorial hints, restart |
| M7 Polish and build | done | procedural audio, time-of-day lighting, balance report, macOS build |

Completion criteria check:

- Menu, 3 days, 9 turns, no console errors: a QA bot (`DebugTurnBot`) played the full game twice in Play Mode through the menu (including restart) with no errors.
- 5 endings reachable: confirmed by the headless simulator (`docs/BALANCE.md`, unit tests `EveryEndingIsReachableWithAScriptedPlayer`).
- Discovery and "bairro percebido": HUD pill, newspaper, final report, cork board.
- macOS build: `Builds/macOS/EchoChamber.app` (214 MB) builds with 0 errors and launches (Metal, Apple M4) with no exceptions in `Player.log`. Not visually checked inside the build because the Mac screen was locked during the check; Play Mode in the Editor was checked with screenshots.
- 10 minutes of play: about 90 s per turn (printing 3 to 4 slips, decision time, 26 s simulation, newspaper) so 9 turns are 12 to 14 minutes plus intro and day cards. Not timed with a human.

## How to run everything

- Play: open `Assets/_Project/Scenes/Main.unity` and press Play (needs Unity 6000.6.1f1). Or run the build `Builds/macOS/EchoChamber.app`.
- Rebuild the scene from code: menu `Echo Chamber/Build Main Scene` (street, room, camera rig, UI, audio, NavMesh). Manual scene edits are lost on rebuild; change the builders in `Assets/_Project/Scripts/Editor`.
- Re-import content: menu `Echo Chamber/Import Content From docs-data` (`docs/data/*.json` to `GameContent` asset). Tuning numbers live in `Assets/_Project/Data/TuningConfig.asset`.
- Tests: menu `Echo Chamber/Run EditMode Tests`, results in `Logs/test-results.txt` (52 tests).
- Balance report: menu `Echo Chamber/Write Balance Report` writes `docs/BALANCE.md` (about 1 min).
- Console mirror: `Logs/console.txt` (written by `ConsoleCapture`).
- Build: `unity command build run --target StandaloneOSX --outputPath <path>.app --confirm true`, then poll `unity command build status`.
- QA bot: add `DebugTurnBot` to the GameManager object in Play Mode (not in the scene by default) and raise `GameManager.timeScale`.
- Controls: A amplify, O hide, N normal, Space lever, Esc back to desk view, mouse for everything else. Debug: `GameManager.timeScale`.

## Design iteration (2026-11-06)

Point 1 of the design review done: boss pressure and imposed posts (see `docs/DECISIONS.md`). 58 EditMode tests green. In `docs/BALANCE.md` all-normal went from 100% "Alive" to 85% (7% Locked), tension 25% to 47%; target-balance still wins 72%. Not yet checked visually in Play Mode: the "IMPOSTO" tag on the slip, the boss line and the end-of-day warning.
Point 4 done: limited stamp ink (2 hides per turn) plus resentment of silenced authors; all-hide went from 100% to 76% "Alive", target-balance 76%. 63 EditMode tests green. Silenced authors now show a visible `Silenciado` reaction (`x`, purple) that can be noted on the cork board; 67 tests green. 
Next from the review: point 2 (proposal approved in principle but parked, see `docs/PROPOSAL_PinsOnCorkBoard.md`; decisions still to confirm), point 3 is done (epilogue by tier and "Equilibrio raro" needs 40% understanding; the slip forecast is parked in `docs/PROPOSAL_ForecastOnSlip.md`). 72 EditMode tests green. Point 5 done: 15 dilemma posts imported (`dilemma: true` in `docs/data/posts.json`, reviewed by the user; post 12 is Seguros Fonseca), 50% of random slots. Balance report: oracle-per-post 84% Balance vs target-balance 52% (was 76%), so reading posts beats the category rule; 78 EditMode tests green. Side effect: all-normal is back to 95% Alive. Remaining from the review: 6 (playtest with someone who never saw the game).

Visual check (2026-11-07): the user played and tested all of points 1, 3, 4 and 5 (slip tags and ink label, boss lines, `x` Silenciado icon, epilogue, dilemma posts) in the editor and confirmed everything works. Sixth ending "Despedido" is deferred until there are more days and posts.

## Open items after the design review (2026-11-07)

- Point 6: playtest with someone who never saw the game (are the reactions readable from the window? is the tutorial enough?). Not done.
- Passivity is still safe: all-normal ends "Alive" in 95% of runs (`docs/BALANCE.md`).
- The "Bairro percebido" threshold for "Equilibrio raro" (40%) is lenient: 1 note per turn already passes. Raise `endingBalanceUnderstanding` in `TuningData` (and in `TuningConfig.asset`) if it should demand more.
- Dilemma posts make target-balance (rule by category) lock the neighbourhood in 16% of runs and the slip pattern "observado: medo x3" less reliable. Feel it in play, and add a tutorial hint that the category colour no longer says everything.
- Parked proposals: pins on the cork board (`docs/PROPOSAL_PinsOnCorkBoard.md`) and slip forecast (`docs/PROPOSAL_ForecastOnSlip.md`), best done together.
- Sixth ending "Despedido": only when there are more days and posts.
- Nothing from the design review is committed to git yet (points 1, 3, 4, 5 and the Silenciado reaction).
- `Builds/macOS/EchoChamber.app` was built before the design review changes; rebuild it before delivering. No Windows build.

## Known problems and future improvements

- Reaction symbols use ASCII glyphs (`!`, `#`, `+`, `$`, `z`) instead of the prototype heart and euro icons.
- Room extras not ported: dust motes, light shafts, cables, framed poster artwork (posters are flat colours).
- Characters are small from the window view (same scale as the prototype). Window view camera shows the building edge at the bottom.
- Square string lights at night were not confirmed visually.
- Relations are discovered generously: one observation can reveal many pairs (same rule as the prototype), so the cork board can get crowded with red strings late in the game.
- Doing nothing (all NORMAL) now ends as "Bairro vivo, app em perda" in 85% of seeds (was 100%), see `docs/BALANCE.md`. Hiding everything is 76% (stamp ink and silenced authors).
- The Unity AI generators (audio, image) report `NoSubscription` for this account, so audio is synthesised in code. Sound design is functional, not polished; levels were not checked by ear.
- URP logs that Depth of Field and Panini post-process shaders are stripped in the build. They are not used.
- Windows build not done (only the macOS module is installed).
- `unity test` cannot run while the Editor has the project open, hence the menu-based test runner.
