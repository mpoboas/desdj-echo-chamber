# Decisions

Format: date, decision, reason.

- 2026-11-03: GLB sources live in `prototipo-assets/` (the docs say `assets/`). Reason: `assets/` would collide with `Assets/` on case-insensitive macOS. Imported copies go to `Assets/_Project/Art/`.
- 2026-11-03: No Git LFS. Reason: `git-lfs` is not installed and the binaries are small (about 5 MB); the user chose to skip it. No `.gitattributes` LFS rules.
- 2026-11-03: Commits stay local on `feature/unity-port`, no pushes, no co-author trailer. Author is the repo git identity. Reason: user instruction.
- 2026-11-03: Simulation assembly (`EchoChamber.Simulation`) has `noEngineReferences`. Data classes are plain `[Serializable]` C# classes; ScriptableObjects in `EchoChamber.Game` only wrap them. Reason: keeps the simulation testable and runnable headless without a scene.
- 2026-11-03: One `EchoChamber.Game` assembly covers `Scripts/Game`, `Scripts/Room` and `Scripts/UI`. Editor tooling is `EchoChamber.Editor`; tests are `EchoChamber.Tests` (EditMode). Reason: fewer cross-assembly references, same separation that matters (Simulation vs presentation).
- 2026-11-03: Input uses the new Input System only (project already has `activeInputHandler: 1`).
- 2026-11-03: Windows build is out of scope tonight: only the macOS Standalone module is installed. The completion build is macOS.
- 2026-11-03: Content is one `GameContent` ScriptableObject (all posts, days, neighbours, places, endings) and one `TuningConfig` ScriptableObject, instead of one asset per post. Reason: fewer assets, same editability, import from docs/data/*.json is one click (`Echo Chamber/Import Content From docs-data`). TuningConfig is only created if missing so inspector edits survive re-imports.
- 2026-11-03: The simulation owns the logical 2D positions and paths of the neighbours (1000x640 world, speed 62/s, crosswalk waits on the pedestrian light). The 3D NeighbourAgent follows the simulated position through WorldMap using a NavMeshAgent. Reason: contagion radii, relation discovery and headless balancing must not depend on the scene.
- 2026-11-03: Enum members use English names (Sens/Com/Ent/Pub/Loc, Anxious/Sceptic/...). Player-facing Portuguese strings (event texts, reaction labels, trait descriptions) live in the Game layer, not in the simulation.
- 2026-11-03: Unity MCP drops during domain reloads. Workflow: write files, `Assets/Refresh`, wait for `unity pipeline list` to show the server reachable, then call MCP tools. Tests run through the `Echo Chamber/Run EditMode Tests` menu item because `unity test` needs the project closed.
- 2026-11-03: The 3D scene keeps the prototype coordinates but mirrors X (`WorldMap.FromProto`, `SceneBuilderUtil.P`), because glTFast mirrors X on import. This keeps the render identical to the prototype (camera looks along -Z, +X to the right of the screen in prototype space).
- 2026-11-03: World-space text (signs, reaction glyphs) uses legacy `TextMesh` with the built-in LegacyRuntime font, and screen UI will use uGUI `Text`. Reason: dynamic font, covers Portuguese accents, no TextMeshPro essentials import needed.
- 2026-11-03: Reaction glyphs are ASCII-safe (`!`, `#`, `+`, `$`, `z`, `..`) instead of the prototype symbols (heart, euro), because the built-in font may lack them.
- 2026-11-03: Unity AI generators report `NoSubscription` in this account, so audio (M7) will be synthesised procedurally in code (WAV generation), not generated with Unity AI.
- 2026-11-03: The scene is built by code (`Echo Chamber/Build Main Scene`, `MainSceneBuilder` + `StreetBuilder`), not hand-placed. Re-running it rebuilds Main.unity from scratch, so manual scene edits must go in the builder.
- 2026-11-03: Play Mode in the background needs `set_run_in_background` + auto tick via the MCP, otherwise frames do not advance while the Editor is unfocused.
- 2026-11-03: Slips are 3D boxes with a world-space uGUI canvas on top (Text/Image), not canvas textures. The print reveal uses a paper-coloured cover that shrinks line by line instead of a clipping plane; the printer body hides the part still inside.
- 2026-11-03: The CRT is a uGUI hierarchy rendered by an orthographic camera into a RenderTexture (`CRTMonitor`), updated at 20 Hz. Neighbours show as neutral dots only.
- 2026-11-03: `DebugTurnBot` plays the game for QA (menu-free). It is not added to the scene by default.
- 2026-11-06: Boss pressure. Failing a day's revenue goal raises `Pressure` by 1 (max 2); meeting it resets to 0. Each level adds `imposedPerLevel` (1) imposed posts to every turn of the next day: high-value sensationalism (60%) or advertising (value >= 0.9), cannot be stamped OCULTAR (forced to NORMAL in `GameSimulation.Publish`). Reason: goals had no consequence and doing nothing (all-normal) ended "Bairro vivo, app em perda" in 100% of seeds. No sixth ending ("Despedido") on purpose: it only makes sense with more days and posts, so it stays for the content-expansion phase. Tuning in `TuningData` (`pressureMax`, `imposedPerLevel`, `imposedSensChance`, `imposedMinValue`).
- 2026-11-06: Stamp ink and silenced authors. The OCULTAR stamp has `hidesPerTurn` (2) uses per turn (`GameSimulation.InkLeft`, enforced in `Publish`: extra hides go out as NORMAL; imposed posts never use ink). Hiding a post makes its author feel silenced: desc +`hiddenAuthorDesc` (0.35), pert -`hiddenAuthorPert` (0.20), applied on delivery. Post authors are now chosen in the simulation (`AuthorOf`, seeded) instead of in `TurnManager`. Reason: all-hide ended "Alive" in 100% of seeds because hiding was free. Values were raised from 0.08/0.05 because a one-neighbour effect barely moves the averages. Result in `docs/BALANCE.md`: all-hide 76% Alive, target-balance 76% Balance. Note: `TuningConfig.asset` keeps its own copy of values; after changing defaults in `TuningData`, update the asset too (the balance report reads the asset).
- 2026-11-06: New visible reaction `Silenciado` (glyph `x`, purple, "ficou calado e zangado"). When a hidden post is delivered, its author gets this reaction for `reactionDuration` (9 s) so the player can see and note the cost of silencing. Noting it does not count towards trait discovery, category patterns or relations (it is caused by the player, not by personality); it is counted in `DiscoveryModel.SilencedNoted`. Reason: the resentment was only two hidden numbers, which breaks "see behaviour, never states". Numbers and endings are unchanged.
- 2026-11-06: "Bairro percebido" now matters. (1) "Equilibrio raro" also needs `endingBalanceUnderstanding` (40%); if the neighbourhood is balanced but understanding is lower, the ending is "Gentrificacao silenciosa" (`GameSimulation.BalanceMissedForUnderstanding` is set, and the final report says so). "Bairro vivo, app em perda" is not gated. (2) The final report adds an epilogue line by tier (`epilogueMid` 35%, `epilogueHigh` 65%, in `Texts.Epilogue`). (3) Headless policies now simulate a diligent player who notes up to `AutoPolicy.NotesPerTurn` (4) reactions per turn; `target-balance-no-notes` never notes. No forecast on the slip: parked in `docs/PROPOSAL_ForecastOnSlip.md`. Calibration: even 1 note per turn gives about 45% understanding, so 40% only stops players who almost never open the notebook; raise `endingBalanceUnderstanding` if it should demand more.
- 2026-11-07: Dilemma posts (point 5). The pool gets about 15 posts whose effects mix opposite directions so the category label no longer predicts the effect (`PostData.dilemma`). Each random slot rolls `dilemmaChance` (50%) to take one, only for categories that have some. Imposed posts never use dilemmas. Drafted by Claude, reviewed by the user before import (`docs/DRAFT_DilemmaPosts.md`). `oracle-per-post` policy decides by real effects as the upper bound for the balance check.
- 2026-11-07: The 15 dilemma posts were approved and imported (post 12 author changed from Seguros Aurora to Seguros Fonseca to avoid two "Aurora" businesses). `oracle-per-post` was retuned to maximise revenue while avoiding clearly harmful posts (amplify unless net effect <= -3, hide at <= -5, all faders 90), because the first version optimised cohesion only and ended "Alive". Result: oracle 84% Balance vs target-balance 52% (criterion: at least +10 points, target-balance between 45% and 70%). `DilemmaPostTests.ReadingEveryPostBeatsTheCategoryRule` guards it. Side effect to watch: all-normal went from 85% to 95% Alive and target-balance now locks the neighbourhood in 16% of runs.
- 2026-11-08: Design pivot to v2 ("Central de Feeds"). Playtest of v1 by the project owner: no clear objective, too much information at once, the tutorial gives away the premise, the notebook and cork board are not needed to win, and amplifying every post without reading wins all goals. Decision: the player now chooses which neighbour's feed each post goes to (instead of stamping amplify/hide), the CRT becomes a wall of live phone feeds (doomscroll), the hidden system is engagement versus polarisation/isolation (TikTok-style), and the game is 5 days with one new thing per day, starting with 3 focal neighbours (Rosa, Armando, Tiago) and growing to 5 (Leonor, Hugo). Full design in `docs/GDD.md` and `docs/GDD_Posts.md`. Reason: v1 ported the three.js prototype rule by rule without a designed player experience. The simulation (utility AI, contagion, NavMesh) is kept.
- 2026-11-08: Removed from the design (code stays until its phase): printer and slips, stamps A/O/N, lever, mixing desk, long newspaper, category colours, ink, tension/cohesion as visible numbers. Kept: control room, phone, CRT (as feed wall), window (starts closed, opens on day 3 as the reveal), cork board (unlocked on day 3), Dr. Valente, new colleague Sara.
- 2026-11-08: Failing never ends the game. Missing the boss target gives a warning; three warnings lead to the "Despedido" ending. Posts have roles (base, trap, bridge, clue, noise). Authors: named neighbours for almost everything, "Anonimo" only for inflamed trap posts, institutions for news and ads. Colleague stays ambiguous (name Sara). Posts start as text; short looping videos are parked for the polish phase. Art bible and day calibration are parked until the game runs. All decided by delegation from the project owner.
- 2026-11-08: `docs/ScopeDocument.md` (D1) describes v1 and was already submitted; it is not edited. `docs/PrototypeSpec.md` and `docs/UnityPortPlan.md` are marked as legacy v1 references.


## 2026-11-08: Central de Feeds num LCD 16:9, um foco e periféricos

- **Decisão:** a Central de Feeds aparece num ecrã LCD 16:9 na secretária da sala (não numa cena separada, não no CRT 4:3). Um telemóvel em foco (grande, com vídeo, comentários, likes) e os restantes vizinhos em cartões pequenos que espelham o vídeo e só sinalizam eventos (anel a pulsar quando gostam, comentam ou se zangam). O jogador escolhe quem ver.
- **Motivo:** três feeds lado a lado já cansam a vista e cinco no dia 5 seriam ilegíveis. O 16:9 dá a máxima área.
- **HTML:** `docs/prototypes/central_feeds.html` e `echo_chamber.html` serviram só para provar que a UI podia ficar bem. São referência visual. O jogo faz-se em Unity (não há fase HTML no plano).

## 2026-11-08: Fase 1 em Unity (decisões de implementação)

- **UI:** UI Toolkit (`CentralFeedsView`, `FeedPhoneView`, `TileView`, `UI/CentralFeeds.uss`) desenhada numa RenderTexture 2560x1440 (layout 1600x900, escala 1.6) mostrada no LCD. Motivo: o uGUI da primeira tentativa ficou fraco. Painéis UI Toolkit em RenderTexture não recebem eventos de rato do EventSystem, por isso o rato é lido à mão em `FeedGameController.PollMouse` (clicar em cartões, arrastar posts, botões de velocidade e HUD). A RenderTexture precisa de depth/stencil (sem ele, `overflow: hidden` com cantos redondos desenha retângulos brancos).
- **Vídeos (revoga o "adiado" do GDD §15):** 11 clips 2D de 10 s em loop (`Assets/_Project/Art/Videos/feed_*.mp4`), gerados das animações em canvas do protótipo HTML com Chrome sem cabeça e ffmpeg, tocados com VideoPlayer. O texto grande sobre o vídeo é uma imagem por post (`Art/Overlays/overlay_<id>.png`), também gerada do HTML, porque a letra do Unity saía oca. Posts apontam para o clip pelo campo `clip` e para o texto pelo campo `overlay` em `docs/data/feed_posts.json`.
- **Cansaço (decidido pelo dono do projeto):** cada vizinho gasta energia a ver vídeos aborrecidos. Sem energia, pousa o telemóvel e deixa de contar tempo na app. Um post bem entregue acorda-o e prende-o mais uns vídeos. É isto que obriga a olhar para os cartões e a servir quem está parado. Valores em `FeedTuning`.
- **Posts no dock (decidido pelo dono):** até 4 posts pendentes ao mesmo tempo na secretária (o GDD falava em "um post"). Chegam a horas fixas durante o dia de 90 s.
- **Resposta imediata (GDD §4):** um post entregue interrompe o vídeo atual e passa a seguir em menos de 2 s (`FeedTuning.interruptSeconds`).
- **Sem números (GDD §6):** a meta é só uma barra. Os cartões dos vizinhos não mostram tempo. O Valente fala o número ao telefone.
- **Dia:** 90 s de jogo, 5 posts, meta em minutos de "tempo na app" (`dayGoals` 7, 11, 15, 19, 24, por calibrar). Avisos e despedido em `FeedCareer`. Telefone (clicar no telefone da sala ou em "Atender"), Sara no dia 1, Valente depois, resumo de fim de dia. Textos em `docs/data/feed_dialogue.json`. Janela com estores fechados nos dias 1 e 2.
- **v1 removido (só apresentação):** impressora, carimbos, alavanca, mesa de mistura, tubo, jornal, HUD e fluxo de turnos, CRT, `MainSceneBuilder`, `RoomBuilder` e a cena `Main`. Ficam a rua, os vizinhos (NavMesh), a simulação v1 e a cortiça para a Fase 2 (os 6 sinais visíveis vêm do estado escondido dos vizinhos, ainda por ligar).

## 2026-11-27: IA dos vizinhos orquestrada pelo Unity Behavior (branch `ai`)

- **Pacote:** `com.unity.behavior` 1.0.16. A 1.0.17 também é compatível (mínimo 6000.0.16f1), mas o editor 6000.6.1f1 traz a 1.0.16 como versão recomendada, por isso ficou essa.
- **Divisão de responsabilidades:** o relógio contínuo (caminhar pela rota, descontar o tempo de permanência) continua na simulação, porque usa o `dt` da simulação, que respeita o `timeScale` e o abrandamento da fase de decisão. Os passos discretos (reagir a um post, pedir ao UtilityBrain o próximo destino) passam a ser chamados pelo behavior graph. Toda a decisão, o contágio e os sorteios aleatórios continuam em `Simulation` (C# puro, `SimRandom` com semente).
- **`NeighbourRoutine` (novo, Simulation):** o ciclo do vizinho saiu do `GameSimulation` para esta classe. Tem dois modos: interno (`ExternalControl = false`, usado nos testes, no runner headless e no relatório de balanço) faz tudo como antes; externo (`true`, Play Mode com graph) só caminha e desconta o tempo, e o graph chama `ReactToPost` e `Decide`.
- **Reação a um post:** o `PostDelivery` continua a sortear o novo tempo de espera no mesmo sítio (a ordem dos sorteios não muda), mas guarda-o em `Neighbour.PendingPostDwell`. O corte do tempo é feito por `NeighbourRoutine.ReactToPost` antes de descontar o passo seguinte, o que dá exatamente o mesmo resultado que cortar no momento da entrega.
- **Equivalência provada:** antes e depois da refatoração, 12 corridas headless (3 políticas x 4 sementes) e 3000 passos de uma corrida com semente 7 deram o mesmo SHA1 de todos os resultados e posições (`38-81-B3-...-B8-2B`). Ficheiros em `Logs/fingerprint_before.txt` e `Logs/fingerprint_after.txt` (não versionados).
- **Ordem determinista no Play Mode:** os `BehaviorGraphAgent` ficam desativados e o `NeighbourBehaviorDriver` corre-os à mão, por ordem de índice do vizinho, logo depois do tick do `GameManager`. Assim os sorteios das decisões acontecem sempre pela mesma ordem. Diferença conhecida em relação ao modo interno: no Play Mode a decisão acontece no fim do frame em que o tempo acabou (atraso máximo de um frame, invisível).
- **Graph:** `On Start (repeat) > Try In Order > [Is Walking? > Follow Route] [Got a Post? > React to Post] [Wait Over? > Choose Next Place] [Wait at Place]`. As verificações são nós de ação que devolvem Success ou Failure (em vez de `Condition` com `Conditional Branch`), porque assim o graph fica legível e o asset pode ser gerado por código sem montar modelos de condição.
- **Graph gerado por código:** `Echo Chamber/AI/Build Neighbour Behavior Graph` cria `Assets/_Project/Data/AI/NeighbourBehavior.asset`. A API de autoria do pacote é `internal` e só está exposta a `Assembly-CSharp-Editor`, por isso o construtor vive em `Assets/_Project/Behavior/Editor/` (pasta sem asmdef). Pode ser aberto e lido no editor de Behavior Graph; se for editado à mão, voltar a gerar apaga essas alterações (mesma regra das cenas).
- **Cena de verificação:** a `Game.unity` v2 ainda não tem rua nem vizinhos (só chegam na Fase 2, com os estores ao dia 3). Para ver a IA a funcionar há `Assets/_Project/Scenes/AiSandbox.unity`, gerada por `Echo Chamber/AI/Build AI Sandbox Scene` (rua, 14 vizinhos com graph, `AiSandboxDirector` que publica todos os posts como normais e avança turnos e dias). Não entra nas Build Settings.
- **Sem valores novos:** a camada de Behavior não introduz números. Os tempos de espera, velocidades e pesos continuam no `TuningConfig` (ScriptableObject).

## 2026-11-27: Versões do GDD e limpeza dos docs

- **Versões do GDD:** passam a chamar-se só v1, v2 e v3. GDD v1 = o PDF entregue no 2.2 (por dentro diz "versão 0.1"), recuperado do branch `first-prototype` e guardado como `docs/GDD_v1.pdf`. GDD v2 = `docs/GDD.md`, em curso (antes "rascunho v0.2/v0.3"). GDD v3 = a versão final. Motivo: havia demasiadas numerações diferentes.
- **Registo de alterações:** `docs/GDD_CHANGELOG.md` regista tudo o que muda face ao GDD v1, para escrever o v3 sem esquecer nada. Fica a regra no `CLAUDE.md`: cada decisão que mexa no que o GDD descreve entra nesse registo, e `DECISIONS.md`, `PROGRESS.md` e `PLAN.md` são atualizados a cada passo.
- **Docs removidos** (só serviam o design v1; recuperáveis no git, commit `d8b14ca`): `PROMPT_ClaudeCode.md`, `UnityPortPlan.md`, `DRAFT_DilemmaPosts.md`, `PROPOSAL_ForecastOnSlip.md`, `PROPOSAL_PinsOnCorkBoard.md`, `BALANCE.md` (este pode ser gerado de novo pelo menu `Echo Chamber/Write Balance Report`). As entradas antigas deste ficheiro que os citam ficam como histórico.
- **README** reescrito para o design v2 (apontava para a cena `Main.unity`, que já não existe).

## 2026-11-27: Painel de demonstração da IA

- **Decisão:** a cena `AiSandbox.unity` ganha um painel (`AiDebugOverlay`) que mostra o ramo do graph em curso, os estados escondidos, a utilidade de cada ação em tempo real e as últimas decisões, e desenha no mundo a rota lógica (amarelo), o caminho do NavMesh (ciano) e os pares em contágio (magenta). Clicar num vizinho também o seleciona na Hierarchy para o debugger do Unity Behavior. Motivo: mostrar a IA ao professor de forma visual.
- **Pilar "descobres, não és informado":** o painel mostra estados internos, por isso só existe na cena de demonstração e nunca na `Game.unity`.
- **UI Toolkit e não IMGUI:** a primeira versão em IMGUI (`OnGUI`) saía com as cores lavadas ou transparentes. É um problema conhecido do IMGUI em espaço de cor Linear, em particular na Game View em Unity 6 + URP + macOS; a Unity recomenda outro sistema de UI. O painel usa UI Toolkit em modo ecrã, com um `PanelSettings` próprio (`Data/AI/AiDebugPanelSettings.asset`, tema `UI/FeedTheme.tss`), sem tocar nos painéis do jogo.
- **Debugger do Unity Behavior:** liga-se aos agentes mesmo corridos à mão pelo `NeighbourBehaviorDriver` (o pacote dispara o evento de estado em cada tick). Na verificação com o Unity em segundo plano os ícones da janela não se atualizaram; os estados reais dos nós foram lidos por código e estão certos. Falta confirmar com o editor em primeiro plano.
- **Layout do graph:** nós mais afastados no `NeighbourGraphBuilder` para não se sobreporem no editor.

## Decisões do ramo `improve` (Guilherme, 2026-11-25 a 27, feitas sobre o v1)

Trazidas no merge do `improve` (2026-11-30). Descrevem a UI feita sobre o v1; o que se aplica ao v2 é adaptado na integração (ver entrada de 2026-11-30 abaixo).

- 2026-11-25: Coworker character. The existing hint lines get a speaker: a coworker in the basement (name still open), instead of an anonymous "Dica"/"Mesa"/"Talão" caption. She says only the lines that already exist: the four first-turn tutorial tips (`TurnManager`, speaker "Dica") and the desk reminders ("Mesa": printer still busy, faders locked; "Talão": choose a stamp). The "Caderno" lines stay the player's own notes and the "Hint"-styled lines from the Dr. Valente stay his. No new text and no new rules: she never says what neighbours feel or think (pillar "see only what is done"). Planned portraits: neutral/explaining, pointing, gentle reminder, encouraging. Reason: the user wants a counterweight to the boss without changing the concept.
- 2026-11-26: Screen UI moves from code-built uGUI to authored prefabs with TextMeshPro, starting with the HUD (`Prefabs/UI/HUD.prefab`). Supersedes the 2026-11-03 choice of legacy `Text` with the built-in font for screen UI (world-space `TextMesh` is unchanged for now). Reason: the runtime-built UI with the default Arial looked generic and could not be edited in the Inspector. Scripts keep only references and value updates (`HudView`, `HudGauge`); layout, fonts, colours and sprites live in the prefab. Fonts are the prototype's own: Familjen Grotesk (values, text) and JetBrains Mono (labels, keycaps), both OFL, as dynamic TMP font assets in `UI/Fonts`. Rounded 9-slice sprites in `UI/Sprites`. `MainSceneBuilder` instantiates the prefab instead of adding `HudView`. Next screens to migrate: subtitles, tooltip, overlays (menu, newspaper, report).
- 2026-11-26: Subtitles, tooltip and paper overlays are authored prefabs too (`Prefabs/UI/Subtitles.prefab`, `Tooltip.prefab`, `Overlay.prefab`). Paper cards are dynamic, so `PaperCard` (now its own file) clones element templates that live under the inactive `Templates` object of the Overlay prefab (eyebrow, title, headline, para, stat, panel, columns, buttons, logo, masthead, chain, chart label); styling is edited there. Optional size/colour arguments of `PaperCard` still override. The final-report chart geometry is still drawn in code (it is data), with TMP labels. Typography follows the prototype: Rubik Mono One for card titles, Newsreader ExtraBold for the newspaper masthead and headline, Newsreader Italic for quoted posts (via `<font>` tag, so that asset sits in `UI/Fonts/Resources/Fonts & Materials`), Familjen Grotesk for body text, JetBrains Mono for labels. The main menu shows the logo instead of a text title. Secondary buttons (not bound to Enter) are outlined, primary ones filled.
- 2026-11-26: Subtitle portraits. Lines from the boss ("Dr. Valente") show his portrait: neutral for normal lines, annoyed for hint lines, furious for alarms. Coworker lines show her portrait: "Dica" pointing, "Mesa" and "Talão" reminder. Radio and notebook lines have none. Mapping is the `portraits` list on `SubtitleView` in the Subtitles prefab (speaker substring to sprites). Unused for now: boss satisfied/nervous, coworker encouraging/neutral. Reason: simplest mapping by existing speaker and style, no new rules or text.
- 2026-11-27: World-space UI moves to authored prefabs and TextMeshPro too, superseding the 2026-11-03 choice of legacy `TextMesh`/`Text` with the built-in font. Printer slips are `Prefabs/Room/Slip.prefab` (`TurnManager.slipPrefab`; the slip's paper material is in the prefab). The cork board is `Prefabs/Room/CorkBoard.prefab` (card, chip and string templates; `CorkCard` fills a card). The CRT is `Prefabs/Room/CRTScreen.prefab` with its camera rendering into the asset `Art/Materials/crt_screen.renderTexture`, shown by `crt_screen.mat` on the monitor; place markers come from a template and a `placeStyles` list (shape, short name, ring label/colour, inverse/good) instead of code tables; places are still positioned from `docs/data` at runtime. Every 3D `TextMesh` in the scene (signs, clock, sticky note, mixer, neighbour glyphs) is now `TextMeshPro`, sized to the same glyph height; builders use `SceneBuilderUtil.WorldText`. `UiFactory` only keeps `Rect`/`Image` for the final report chart. Reaction glyphs stay ASCII (unchanged), although TMP would now allow symbols.
- 2026-11-27: The title menu is its own full-screen prefab (`Prefabs/UI/MainMenu.prefab`, `MainMenuView` + `MainMenuButton`, canvas sort order 45) instead of a paper card: teal background (`UI/Backgrounds/bg-portrait-teal.png`, cropped to fill), logo on the right, three slanted buttons on the left (`UI/Sprites/ui-parallelogram.png`) that slide right and turn red on hover. Buttons: "Continuar Jogo", "Novo Jogo", "Sair". There is no save file, so "Continuar Jogo" is only enabled while a game is in progress (phase not Intro/End) and is greyed out at launch; it becomes useful once the menu can be opened mid-game or a save exists. The "Como jogar" card was removed from the menu (the intro card already explains the same). Reason: user request, simplest option without adding a save system.
- 2026-11-27: Pause menu on Esc, separate from the title menu (`Prefabs/UI/PauseMenu.prefab`, `PauseMenuView`, canvas sort order 46). In the room, Esc first returns to the desk view (as before); at the desk it opens the pause menu: the teal background at 82% alpha over the room, logo on top and two buttons in the centre, cloned from the title menu buttons. "Continuar" (or Esc again) resumes where the player stopped; "Voltar ao Menu" ends the game (restart) and shows the title menu. While paused `Time.timeScale` is 0, `AudioListener.pause` is on, the HUD and subtitle canvases are hidden (canvas disabled, scripts keep their state), subtitle lifetimes run on scaled time so a caption resumes where it was, and the desk camera keeps its last mouse offset instead of following the cursor. The Esc press that closes the pause is ignored by the room for that frame, otherwise it reopened the pause at once. Esc does nothing while a paper card (newspaper, report) is open, because room input is blocked then. Consequence: since leaving to the title menu ends the game, the title menu "Continuar Jogo" stays disabled until there is a save file.

## 2026-11-30: v2 no `main` e integração da UI do Guilherme

- **Decisão:** o `ai` (que contém o `revamp`) passa a ser o `main`; o v1 completo fica na tag `v1-final`. O `improve` entra por merge (para manter os commits do Guilherme no histórico), mas nos conflitos "apagado no v2 / alterado no `improve`" fica a versão apagada.
- **Regra de UI:** UI Toolkit dentro do LCD (Central de Feeds, já feito); uGUI + TextMeshPro no que fica por cima do ecrã (menu principal, pausa, legendas, retratos nas chamadas). Motivo: aproveita o código e os prefabs do Guilherme sem refazer o LCD. Substitui, para a UI de ecrã, a frase "UI Toolkit (não uGUI)" da entrada de 2026-11-08.
- **Peças a trazer para o v2:** menu principal e pausa, retratos nas chamadas (Valente = chefe, Sara = colega), cartões da cortiça (base do dia 3), HUD e cartões de papel. A adaptação é feita por nós; o Guilherme passa a trabalhar a partir do `main`.
- **Provisório:** três scripts desligados com `#if ECHO_V1_UI_PENDING_PORT` até à adaptação; `CameraRig` deteta a pausa por `Time.timeScale == 0`.
- **Adaptação feita (2026-11-30):** `ScreenHud` (uGUI) substitui o `FeedHud` (UI Toolkit) com a mesma API: chamadas no `Subtitles.prefab` (uma fala de cada vez, clicar avança), cartão do dia e resumo no `Overlay.prefab` (`PaperCard`). `SubtitleView` e `OverlayView` voltam do `improve` sem alterações de lógica (mais `ShowLine`/`Clear`). O telefone a tocar aparece como legenda "Telefone" e atende-se com um clique em qualquer lado ou no telefone da sala (o dia ainda não está a correr, por isso não há nada a perder).
- **Retratos:** `FeedLine.mood` opcional nos dados; `SpeakerPortrait` ganha uma lista de expressões por nome (Valente: neutral, annoyed, furious, nervous, satisfied; Sara: neutral, encouraging, pointing, reminder). Sem `mood` usa o neutro. Motivo: escolha da expressão fica nos dados, não no código.
- **HUD v2:** mostra dia, hora, avisos (x de 3), som e "Voltar à mesa". Os medidores de coesão, tensão e bairro percebido do prefab ficam desligados (pilar "ver só o que se faz"); a meta do dia continua só como barra no LCD. A legenda de teclas do v1 está escondida.
- **Menu e pausa:** o jogo abre no menu principal; "Novo Jogo" arranca a carreira. Esc à secretária abre a pausa; "Voltar ao Menu" e o fim do jogo recarregam a cena. "Continuar Jogo" fica desligado (não há gravação).
- **Cortiça:** construída pelo `GameSceneBuilder` na parede esquerda (mesma posição e vista de zoom do v1), escondida até ao dia 3 (`UnlockFromDay`). Fica vazia até haver caderno (Fase 2).
- **Removidos (só serviam o v1):** `Main.unity` (voltara com o merge), `Slip.prefab`, `CRTScreen.prefab` e material/render texture do CRT, `CrtPlace`, `CrtPlaceStyle`, `FeedHud` e os seus estilos e PanelSettings.

## 2026-11-30: UI do jogo dentro do LCD, com o estilo do Guilherme

- **Decisão:** a UI de ecrã do dia (HUD, legendas das chamadas, cartões de papel) colidia com o LCD e sai. Tudo o que é do dia passa para dentro do painel do LCD (UI Toolkit, `LcdOverlay`): aviso do telefone com botão "Atender", chamadas com retrato e expressão, cartão do dia e resumo de fim de dia em papel creme, e na barra de topo a hora e os avisos. O menu principal e a pausa continuam em ecrã inteiro (uGUI), porque não estão por cima do jogo. Substitui a "regra de UI" da entrada anterior: agora a UI de ecrã é só menus.
- **Câmara:** no início de cada dia e na chamada de fim de dia a câmara vai sozinha para o LCD, para as falas e os cartões se lerem. Clicar no LCD avança as falas; "Atender" e o botão do resumo respondem ao clique mapeado (o painel em RenderTexture não recebe eventos, como antes). O telefone da sala continua a atender.
- **Estilo do LCD:** `CentralFeeds.uss` passa para a paleta e a tipografia do Guilherme: teal escuro (#0A2E36, painéis #0F3D47), creme (#F7E6C8, papel #F1ECE0), castanho (#2B1712) e laranja (#E04A2B) nos botões e destaques, âmbar na barra da meta; Rubik Mono One no título, Familjen Grotesk no texto, JetBrains Mono nas etiquetas. Layout, tamanhos e lógica iguais, exceto os cartões de post (104 px, letra 14) para a segunda fila caber na caixa. A fonte do sistema (SF Pro) deixa de ser usada.
- **Retratos e logo:** o `GameSceneBuilder` passa ao `FeedGameController` o logo e os retratos (`Art/Characters/<Boss|Coworker>/<prefixo>-<mood>.png`; Valente = chefe, Sara = colega).
- **Removidos:** `ScreenHud`, `HudView`, `HudGauge`, `SubtitleView`, `SubtitleItem`, `OverlayView`, `PaperCard` e os prefabs `HUD`, `Subtitles`, `Overlay` (ficam no git, commit `bf29fc6`).


## 2026-12-03: metas fáceis, temporárias

- **Decisão:** `FeedTuning.dayGoals` passa de 7, 11, 15, 19, 24 para 2, 3, 3, 4, 4 minutos, só para testar os 5 dias.
- **Motivo:** do dia 3 em diante as metas antigas não se cumpriam (0% em 200 partidas simuladas) e no dia 5 ficavam acima do máximo teórico. Calibrar a sério depois do rework da distribuição de posts.

## 2026-12-03: rework da secretária (várias ferramentas, escolher quem vê)

- **Decisão (do dono do projeto):** o monitor único sai. A secretária passa a ter telefone fixo, quadro de cortiça (gostos desde o início; medos e irritações depois dos estores), monitor antigo (reações, meta; negócios e tensão depois dos estores), tablet com tabuleiro "Quem é quem" (quem recebe cada post, luz de quem está no telemóvel, botão de todos, alavanca de envio), calendário e relógio decorativos. Um post pode ir para vários vizinhos. Substitui o arrastar do post (2026-11-08) e a UI do dia dentro do LCD (2026-11-30).
- **Escolhas na implementação (por confirmar):**
  - Ao chegar um post a app levanta metade dos vizinhos desse dia, arredondada para cima (`FeedDay.Suggest`): primeiro quem gosta do tema, depois conteúdo inflamado, quem pousou o telemóvel e quem está cansado. Pesos em `FeedTuning`.
  - Alavanca com todos baixados descarta o post, com a penalização antiga.
  - O tablet mostra o post pendente mais antigo; os outros esperam em fila.
  - Cartão do dia, falas, resumo e aviso do toque voltam a ficar por cima do ecrã (`DayOverlay`); o toque atende-se clicando no telefone.
  - Os botões 1x, 2x e 4x ficam no monitor.
- **Só visual, sem efeito:** estabilidade dos negócios (Café, Mercearia, Livraria) e tensão da rua, com valores fixos em `FeedTuning` (`placeholderBusiness`, `placeholderTension`). Motivo: decidir depois se voltam a ser sistemas. Atenção ao pilar "nunca mostrar estados internos como números": são barras sobre a rua, não sobre uma pessoa, mas vale a pena rever.
- **Por rever:** medos e irritações em `feed_profiles.json` e a fala nova da Sara no dia 1 foram escritos nesta sessão; as caras do tabuleiro são geradas por código; o equilíbrio das metas com vários destinatários não foi medido.

## 2026-12-04: arco da v1 de volta, parte 1 (texto)

- **Decisão (do dono do projeto):** recuperar a história da v1 nos 5 dias, sem os 3 dias nem os 14 vizinhos. Do enquadramento só volta o nome da livraria, Letra Viva. Substitui a nota "sai a história da livraria, boatos e fundo imobiliário".
- **Posts fixos e sorteados:** cada dia tem 2 ou 3 posts da história, sempre por uma ordem fixa, e o resto sorteado (as posições são baralhadas). Os da história nunca entram no sorteio. Dados em `docs/data/feed_story.json`. Motivo: antes um boato podia nunca sair, ou um desmentido aparecer sem o boato.
- **Manchete:** o cartão de fim de dia mostra uma linha do jornal do bairro, que conta o que aconteceu e nunca porquê. Sai a frase "O Dr. Valente ficou satisfeito / registou um aviso", que repetia o título.
- **Posts novos (40 a 45):** vêm da v1, com autores atuais. Imagens do texto geradas com Pillow (Arial Black), a imitar as anteriores.
- **Provisório:** a manchete do dia 5 é fixa até existirem os finais. Por fazer: parte 2 (rua) e parte 3 (finais).

## 2026-12-04: parte 3, finais

- **Seis finais**, por ordem: Despedido, Bairro trancado, Bairro adormecido, Equilíbrio raro, Bairro vivo app em perda, Gentrificação silenciosa (`Endings.Evaluate`). Junta os da v1 com os da v2: "dividido" entra no trancado e "cego" na gentrificação. O Despedido, adiado na v1, entra.
- **"O que o jogador percebeu":** substituído por tempo à janela depois de abrir os estores (20 s, `finalLookSeconds`). A viragem automática da câmara não conta.
- **Apresentação:** no último dia não há resumo do dia; 15 s na praça sem texto (`Endings.Dress` e `StreetSignals.Gather` põem a rua de acordo com o texto) e um cartão. A manchete do dia 5 deixa de ser mostrada.
- **Metas:** 5, 8, 8, 12, 13 (substituem as temporárias 2, 3, 3, 4, 4, com que enviar só conteúdo calmo ganhava sempre).
- **Memes:** memes e desporto não inflamados enviados pelo jogador prendem 9 vídeos e rendem 2,2 vezes mais (`passiveRetention`, `hookVideosPassive`). Sem isto o Bairro adormecido não acontecia.
- **Simulação (60 partidas por estratégia):** seguir a app: 0 avisos, trancado 29, gentrificação 20, equilíbrio 11. Só calmo: despedido 7, vivo 38, equilíbrio 11, adormecido 4. Misturar com cuidado: equilíbrio 52, vivo 8. Só memes: despedido 34, adormecido 23. O equilíbrio assume que se olhou para a rua.

## 2026-12-04: parte 2, passo 3, acontecimentos na rua

- **Estado do bairro:** três valores escondidos (medo, desconfiança, apoio à livraria) sobem e descem com o que cada um vê. Cada post diz o que faz (`fear`, `distrust`, `support` em `feed_posts.json`); os vídeos de fundo pesam 0,12. `StreetState` calcula a rua de cada manhã; os números estão no `FeedTuning`.
- **Acontecimentos:** PSP a patrulhar no dia 4 e cartaz do fundo na praça no dia 5 (sempre); protesto na Junta com desconfiança alta (5 figurantes); estores da mercearia com medo alto; no dia 5 a Letra Viva fecha ("TRESPASSA-SE") ou resiste (faixa "SALVEMOS A LETRA VIVA") conforme o apoio, que perde um pouco por dia; praça cheia e com luzes a partir do dia 3 se ninguém estiver zangado, isolado ou fechado.
- **Barras do monitor:** Café, Mercearia, Livraria e tensão passam a ser o estado real (antes eram valores fixos). Substitui o "só visual" de 2026-12-03.
- **Placas:** o texto das placas da rua e da caixa de fusíveis ficava atrás da placa; corrigido no `Label`.

## 2026-12-04: parte 2, passo 2, os 6 sinais na rua

- **Sinais:** no início de cada dia, o estado escondido de cada um dos 5 vizinhos dá um sinal. A decisão por utilidade favorece o sítio do sinal (`signal*` no `TuningConfig`); encontros e afastamentos são tratados em `StreetSignals`.
- **Como se vê:** fica em casa (não sai); cabeça baixa (telemóvel aceso na mão); discute (braços à frente, virado para quem tem menos em comum); evita (vai embora quando essa pessoa chega); visita e sorri (vai ter com quem tem mais em comum, acena e fica a conversar, os modelos não têm sorriso); café (vai ao café).
- **Limiares:** separados por sinal no `FeedTuning` (isolamento e apatia sobem juntos, com o mesmo limiar a cabeça baixa nunca aparecia).
- **Vídeos de fundo:** passam a pesar 0,12 do que pesa um post enviado pelo jogador (`autoExposureWeight`) e nunca incluem posts da história. Sem isto as escolhas do jogador quase não mudavam o resultado.
- **Vista:** com os estores abertos, clicar na janela leva a uma vista mais próxima da praça; da vista anterior as pessoas eram pequenas demais.

## 2026-12-04: parte 2, passo 1, vizinhos a andar na rua

- **Modo livre:** a simulação dos vizinhos ganha a fase `Free`: decidem, andam e contagiam-se sempre, sem turnos, posts nem anéis de crise. A decisão continua por utilidade, orquestrada pelos behavior graphs.
- **Sem acumulação num sítio:** sem posts nem noite, a pertença subia ao máximo e todos iam para o café. Só no modo livre: a pertença volta a um valor de repouso e cada ação escolhida há pouco perde utilidade (`freeHabit*`, `freeRestPert` no `TuningConfig`).
- **Quem se vê:** os 5 vizinhos da app têm um disco da sua cor (a partir do dia em que entram); os outros 9 são figurantes sem nome, sem disco. Saíram os símbolos sobre as cabeças e os cliques para anotar.
- **Janela:** clicar nela aproxima; Esc volta.

## 2026-12-05: tutorial guiado nos dias 1 e 3

- **Porquê:** no playtest, uma pessoa que não conhecia o jogo sentiu-se perdida a maior parte do tempo.
- **Como:** a Sara diz uma frase por passo, um círculo marca a ferramenta e o passo avança com a própria ação (não com "seguinte", exceto nos passos só de leitura). O relógio fica parado. "Saltar tutorial" sempre visível.
- **Post de treino:** vai para os ecrãs como um post normal, mas não conta para a meta, não custa nada e não altera o estado de ninguém (`FeedDay.Practice`). Enquanto dura ninguém pousa o telemóvel. A alavanca só funciona quando o guia lá chega.
- **Pilar "descobres, não és informado":** o tutorial explica as ferramentas, nunca o efeito do que se envia. Calendário e relógio ficam de fora por serem decorativos.
- **Dia 3:** o primeiro passo é só o círculo na janela, sem frase (decisão do dono: a fala do telefonema já o diz).
- **Falas do dia 1:** das três falas da Sara antes do telefonema fica só a apresentação; as outras duas repetiam o tutorial.

## 2026-12-05: ajustes ao tutorial pedidos pelo dono

- **Dr. Valente só depois:** no dia 1 o primeiro telefonema é a Sara ("Sou só eu a testar-te, mas está atento."). O telefonema do chefe vem no fim do tutorial. Quem salta o tutorial antes de atender ouve logo o chefe.
- **Fecho:** o dia 1 acaba com "Pronto, agora já sabes tudo o que precisas de saber. Boa sorte!".
- **Dia 3 deixa de ser um percurso:** não há círculo na janela (a Sara acabou de dizer que não olharia). Cada explicação (rua, cortiça, monitor) aparece na primeira vez que o jogador lá vai, e fica à espera nos dias seguintes se não for. O dia arranca logo; o relógio só para enquanto a explicação está no ecrã.
- **Monitor:** em vez do círculo, ilumina-se a parte em causa (cartões, barra da meta, negócios); visto da secretária, o ecrã inteiro.

## 2026-12-05: marcas do tutorial no monitor

- Substitui o ponto "Monitor" da entrada anterior (pedido do dono). Da secretária volta o círculo a indicar o monitor; o ecrã inteiro já não se acende. No monitor, a moldura marca um só cartão (`card` em `feed_tutorial.json`, o segundo) e o passo só avança com esse; no passo da meta marca só a barra.

## 2026-12-05: clicar fora da ferramenta volta à secretária

- **Pedido do dono.** Aproximado do monitor, da cortiça, do tabuleiro e tablet ou da janela, um clique fora volta à vista da mesa, tal como o Esc.
- **O que conta como ferramenta:** o retângulo à volta das suas partes clicáveis, com uma margem (`RoomInput.toolMargin`), para os espaços entre cartões e alavanca não fecharem a vista. Clicar noutra ferramenta passa direto para ela; só um clique que não apanha nenhuma volta à mesa (correção do dono no mesmo dia). O aviso do canto e a frase da Sara passam a dizer que se pode clicar fora.
- **Rua:** fica só o Esc, porque o ecrã inteiro é a rua.

## 2026-12-05: proposta rejeitada, só a etiqueta decidir o clique

- Chegou a ser proposto que, aproximado de uma ferramenta, só um clique com etiqueta por baixo ficasse nas ferramentas e todos os outros voltassem à secretária (incluindo a rua). **O dono não quis.** Mantém-se a regra anterior, com a margem à volta de cada ferramenta e a rua só com Esc.

## 2026-12-05: sons da secretária e trânsito

- **Pedido do dono:** campainha de um toque quando chega um post, sons do botão TODOS, da alavanca, dos quadrados do "Quem é quem" e dos estores, e carros ao longe, abafados dentro do escritório e nítidos à janela.
- **Feito em código:** `ProceduralAudio` foi reescrito para o v2 (os sons e ambientes do v1 saíram; já não estava na cena). O `FeedGameController` acrescenta-o ao arrancar, por isso não é preciso reconstruir a cena. Volumes e filtro em `AudioMix`, no inspetor do `FeedGameController`.
- **Abafado:** filtro passa-baixo e menos volume; abre nas vistas Janela e Rua, mesmo com os estores fechados.
- **Trânsito:** ciclo de 24 s, não sincronizado com os carros que se veem na rua.
- Os botões do menu e das falas continuam sem som (não pedidos).
- O trânsito só deixa de estar abafado na vista da Rua (estores abertos); na vista da Janela, com os estores em baixo, continua abafado (correção do dono em 2026-12-06).
- No menu principal não há som do jogo: o trânsito só arranca com a partida (correção do dono no mesmo dia).

## 2026-12-06: nome do vizinho ao passar o rato na rua

- **Pedido do dono:** além do círculo de cor, ao passar o rato num utilizador da app aparece uma etiqueta com o nome.
- Só na vista da rua e só para os utilizadores que já entraram na app; os figurantes continuam sem nome. Mostra o nome curto do "Quem é quem", sem qualquer estado.

## 2026-12-06: sons dos sinais e dos acontecimentos na rua

- **Pedido do dono:** som para os sinais e acontecimentos, ao critério de quem implementa, para avaliar depois.
- **Sinais** (`StreetSounds`, só na vista da rua): porta e chave (fica em casa), notificações (cabeça baixa), vozes a discutir, "hmpf" e passos (evita), olá e riso (visita), chávena e colher (café).
- **Acontecimentos:** estore metálico (mercearia), corrente e cadeado (livraria fecha), sineta e palmas (livraria resiste), cântico (protesto), sirene (PSP), papel ao vento (cartaz do fundo), conversa e pássaros (praça cheia). No escritório ouvem-se baixos e abafados.
- **Regras:** só seguem o que já se vê na rua; nada antes de os estores abrirem; a vista final continua em silêncio de sinais e acontecimentos. Volumes em `AudioMix`. Peças de síntese partilhadas em `Synth`.
- **Afinação após o dono ouvir (2026-12-07):** a praça cheia estava alta e repetitiva. Passa a conversas curtas e espaçadas, três variações, volume próprio (`square`) e mais baixo; olá e café repetem metade das vezes; cada repetição varia um pouco o tom.
- **Sons do dono (2026-12-07):** café passa a ser uma gravação de colher na chávena e a praça cheia passa a ser só pássaros (sem vozes). O sinal "cabeça baixa" deixa de ter som. Um ficheiro em `Audio/Resources/Sounds` com o nome de um som substitui o sintetizado (para já só nos sons da rua).
- **2026-12-07, fim de dia em dois momentos:** o jornal sai do cartão de fim de dia e passa a um ecrã próprio, depois do cartão da meta: o botão do dia seguinte escurece o ecrã (fundo opaco cinzento muito escuro, não preto puro), mostra o jornal dobrado desenhado em UI Toolkit, e um clique (só aceite passado 1 s) passa ao dia seguinte. O dono trocou a ordem depois de ver a primeira versão (jornal antes do cartão, fundo preto). Motivo: o dono achou o fim do dia rápido e com tudo colado. Os textos (`article` em `feed_story.json`) contam o bairro sem o ligar ao que o jogador enviou. Dia 5 e despedimento continuam a ir direto ao final.
- **2026-12-07, telefonema da manhã segue o dia anterior:** uma fala de `feed_dialogue.json` pode ter `after` (`met` ou `missed`) e só é dita se o dia anterior correu assim. Usado no dia 2, que dizia "Ontem correu bem" mesmo com a meta falhada.

## 2026-12-07: vídeos da entrega final (promo e demo)

- **Pedido do dono:** os vídeos são feitos pelo Claude; o promo ao estilo de trailer Steam, com música e planos cinemáticos.
- **Captura:** sem Unity Recorder. `TrailerCapture` desliga o CinemachineBrain, move a câmara principal por planos definidos em `docs/videos/promo_shots.json` e grava cada fotograma da câmara (sem HUD) com `Time.captureFramerate`, por isso a gravação não depende da velocidade do editor. O estado do jogo para cada plano monta-se com as funções de dev (saltar dia, forçar protesto e PSP, tocar o telefone).
- **Montagem:** `docs/videos/build_promo.sh` com ffmpeg (cor, barras de cinema, legendas, logo). O ffmpeg instalado não tem `drawtext`, por isso as legendas são PNG feitos por `text_card.swift` com as fontes do jogo.
- **Música:** sintetizada por nós (`promo_music.py`), sem material de terceiros. O toque do telefone é o mesmo do jogo (`PhoneView`).
- **Promo:** não mostra finais nem explica o sistema; só sugere ("O que os prende... é o que os separa.").

## 2026-12-08: GDD v3

- **Decisão:** a versão final do GDD fica em `docs/GDD_v3.md`, com a estrutura de capítulos do GDD v1 e só o que está implementado descrito como feito. O `docs/GDD.md` (v2) fica como documento de trabalho.
- **Diferenças face ao GDD v2 assumidas no v3:** acumular avisos não tira ferramentas nem liberdade (só o terceiro aviso tem efeito, o despedimento); o relatório final com gráfico do v1 foi substituído pela vista final da praça; o caderno não existe (a cortiça mostra os perfis). Motivo: descrever o jogo entregue, não o planeado.

## 2026-12-08: gravação de gameplay

- **Decisão:** gravar gameplay no editor com o Unity Recorder (`com.unity.recorder`) através do menu `Echo Chamber/Record Gameplay` (`GameplayRecorder`, editor), em MP4 1080p30 com áudio. O `TrailerCapture` fica só para planos de câmara guionados.
- **Motivo:** o `TrailerCapture` grava fotogramas sem som; o Recorder dá vídeo com áudio e frame rate constante, sem montagem.

## 2026-12-08: preparação da entrega final (D3.1)

- **Decisão:** a entrega final vive na branch `final-prototype`, com a pasta `Deliverables/` (GDD v3 em PDF, executáveis Windows e macOS em zip, vídeo promocional e vídeo de gameplay). Saíram do repositório os ficheiros de trabalho (`CLAUDE.md`, `PLAN.md`, `docs/PROGRESS.md`, `scripts/`, protótipo three.js, ferramentas dos vídeos, restos do template do Unity). Motivo: entregar só o que o GDD refere.
- **Decisão:** builds de release com `BuildScript` (menu `Echo Chamber/Build`): Windows x64 e macOS Universal, versão 1.0.0, ecrã inteiro em janela, sem o menu de desenvolvimento (F1). A app de macOS leva assinatura ad hoc. Motivo: correr em Macs Intel e Apple Silicon e evitar que o Gatekeeper a dê como danificada.
- **Decisão:** `BehaviorGraphRepair`. Nos builds, o clone do grafo que o `BehaviorGraphAgent` faz com `ScriptableObject.Instantiate` vinha com a árvore de nós estragada (filhos nulos ou a apontar para a raiz), e os vizinhos ficavam sem IA. O asset original carrega bem e o editor não tem o problema. O `NeighbourBehaviorDriver`, antes do primeiro tick, deteta clones estragados e volta a preenchê-los a partir do asset com `JsonUtility`. Motivo: Unity Behavior 1.0.16 com Unity 6000.6, só em player; a correção não mexe no editor.

## 2026-12-08: site de apresentação e build web

- **Decisão:** branch `website` com um site estático em `website/` (Vite, Tailwind CSS v4, PhotoSwipe, Lucide, Fontsource), com as cores, letras e botões inclinados da UI do jogo, e uma página `play.html` com o build WebGL. Deploy no Netlify a partir dessa branch, configurado em `netlify.toml`. Motivo: portefólio; fora do âmbito da entrega. O site está em PT-PT por defeito, com botão para inglês (i18next; a escolha fica guardada no browser). A imagem do hero é um render da rua e dos vizinhos feito no Unity, com fundo transparente, e o logótipo por cima.
- **Decisão:** build web com `BuildScript.BuildWeb`: Gzip com *decompression fallback* (corre em qualquer host sem cabeçalhos), template Minimal. O WebGL não reproduz `VideoClip`, por isso os vídeos são copiados para `StreamingAssets/Videos` durante o build e o `VideoClipSource` usa o URL no WebGL e o clip nas outras plataformas.
- **Decisão:** no WebGL o nível de qualidade é o Mobile, e o `Mobile_RPAsset` passou a ter as sombras da luz principal desligadas. Com elas ligadas, o shader Lit do URP falhava em WebGL ("Mismatch between texture format and sampler type") e a sala aparecia vazia. O botão Sair do menu fica escondido no WebGL, porque um separador do browser não se fecha.
- **Decisão:** o hero do site é a rua em 3D no browser (three.js), em vez de uma imagem. O quarteirão sai do Unity para GLB com `DioramaExport` (menu `Echo Chamber/Export Website Diorama`, com o glTFast), e os nomes das lojas vão num JSON e são desenhados no browser. Os vizinhos e os carros usam os modelos do jogo e são animados no site: os vizinhos com a mesma pose procedural do `RigPose`, a passear pela praça e pelo passeio e a atravessar nas passadeiras. Os carros são cortados por planos de recorte nas pontas do quarteirão, por isso entram e saem pelo corte da maqueta em vez de aparecerem do nada. A imagem estática fica como alternativa enquanto carrega ou se não houver WebGL. Para não pesar no computador de quem visita: 30 fps, resolução no máximo 1,5x, GPU de baixo consumo, o quarteirão fundido numa malha por material (de ~200 para poucas chamadas de desenho), sombras estáticas desenhadas uma vez e manchas de sombra simples por baixo dos vizinhos e dos carros, e a cena para quando o hero sai do ecrã ou o separador fica escondido.
