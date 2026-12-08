# Progress

## RETOMAR AQUI (fecho da sessão, 2026-12-07)

**Estado:** os 5 dias jogam-se de ponta a ponta no ramo `room-rework`, com sala e rua na mesma cena, secretária com várias ferramentas, arco do bairro (texto, rua e seis finais), tutorial, sons e nomes dos utilizadores na rua. O trabalho até 2026-12-05 está no commit `94681c3`; o dono faz o commit do que veio depois (tutorial revisto, sons, nomes na rua).

**Como correr:** `Assets/_Project/Scenes/Game.unity` e Play. F1 abre o menu de dev (saltar dias, sinais, acontecimentos, finais). Depois de mudar JSON: `Echo Chamber/Import Feed Content (v2)`. Depois de mudar builders ou valores de `FeedTuning`: `Echo Chamber/Build Game Scene (v2)`.

**Textos:** tutorial em `docs/data/feed_tutorial.json`; telefonemas em `feed_dialogue.json`; posts em `feed_posts.json`; perfis (cortiça) em `feed_profiles.json`; jornal (título e texto) e posts fixos em `feed_story.json`; finais em `feed_finals.json`.

**Por fazer, por ordem:**
1. Jogar à mão, com o rato: tutorial (incluindo o passo novo no "Quem é quem"), explicações do dia 3, clicar fora das ferramentas e nomes na rua.
2. Ouvir os sons com o jogo a correr: o dono vai trocar os que não parecem o que deviam (ficheiro em `Audio/Resources/Sounds` com o nome do som; para já só os sons da rua são substituídos assim).
3. Playtest com uma pessoa que não conheça o jogo.
4. Recalibrar as metas (5, 8, 8, 12, 13 foram calibradas só com jogador automático).
5. Rever textos: post de treino, medos e irritações na cortiça, falas, finais. A frase do monitor no tutorial diz "Clica num cartão", mas só o cartão marcado faz avançar.
6. Antes da entrega: confirmar no site de origem a licença dos dois sons gravados (`CREDITS.md`).

**Conhecido:**
- Não há `.gitattributes` nem `git lfs`: o repositório guarda os binários no Git normal.
- O carro da PSP passa tapado pelas árvores; a rua só muda de manhã; no dia 5 a manchete já não aparece; nos finais Despedido e Gentrificação a rua fica como estava.
- Se um jogador se perder, pode faltar ainda explicar porque falhou a meta (não tratado).

## ATUAL (2026-12-08): GDD v3

- **Feito:** `docs/GDD_v3.md`, versão final do GDD, com a estrutura do GDD v1 (capítulos 1 a 14) e o conteúdo do jogo tal como está implementado (GDD v2, DECISIONS, CHANGELOG, dados e `FeedTuning`).
- **Por fazer:** o grupo rever o texto; exportar para PDF; atualizar os números se as metas forem recalibradas depois do playtest.

## ATUAL (2026-12-07): jornal no fim do dia

- **Feito:** depois do telefonema, cartão da meta com avisos e "Dia N"; o botão mostra o jornal (título e texto curto) sobre um fundo escuro; um clique passa ao dia seguinte.
- **Verificado:** 139 testes EditMode a passar; fim do dia 2 em Play Mode, com clique de rato injetado e capturas.
- **Por fazer:** o dono jogar à mão, avaliar o ritmo (tempos em `DayOverlay`) e rever os quatro textos.

## ATUAL (2026-12-07): vídeos da entrega

- Promo de 30 s (primeira versão): planos em `docs/videos/promo_shots.json`, gravados com `TrailerCapture` (Play Mode, via MCP), montados com `bash docs/videos/build_promo.sh`. Saída em `Recordings/promo_build/echo_chamber_promo.mp4` (pasta fora do Git).
- Para regravar: Play, novo jogo, preparar o estado com as funções de dev, `TrailerCapture.Ensure().Record(lista, plano, "Recordings/promo/<plano>")` por plano; `Still(...)` tira um fotograma de teste para enquadrar.
- Gravar gameplay livre: pacote Unity Recorder 5.1.8. Em Play Mode, menu `Echo Chamber/Record Gameplay` (Cmd+Shift+R) liga e desliga; sair do Play Mode também para. MP4 H.264 1920x1080 a 30 fps com áudio, em `Recordings/gameplay/` (`GameplayRecorder.cs`).
- Promo aprovado pelo dono (commit `48fe50d`, ramo `videos`). A demo de gameplay (máx. 2 min) é gravada pelo dono.

## ATUAL (2026-12-06): sons da rua

- **Atualização (2026-12-07):** café e praça cheia (pássaros) passam a gravações do dono; "cabeça baixa" sem som.
- **Feito:** som para os 6 sinais e os 7 acontecimentos (lista em `docs/DECISIONS.md`, 2026-12-06).
- **Verificado:** em Play Mode pelo menu de dev, todos disparam; nada antes dos estores. Testes EditMode a passar.
- **Por fazer:** o dono ouvir e avaliar (F1: secções de sinais e acontecimentos).

## ATUAL (2026-12-06): nomes na rua

- **Feito:** na vista da rua, passar o rato num utilizador da app mostra o nome.
- **Verificado:** em Play Mode, com o rato injetado e captura. Falta experimentar à mão.

## ATUAL (2026-12-05): sons

- **Feito:** campainha por cada post que chega, botão TODOS, alavanca, quadrados, estores e carros a passar (abafados no escritório, mesmo a olhar para a janela com os estores em baixo; nítidos só na vista da rua). Volumes no `FeedGameController`, campo `sound`. Passo novo no tutorial a apresentar o tabuleiro "Quem é quem".
- **Verificado:** 139 testes EditMode a passar; em Play Mode os sons disparam e o trânsito muda de volume e filtro com a vista.
- **Por fazer:** ouvir e ajustar à mão (ninguém ouviu ainda); ver o passo novo do tutorial no ecrã. Botões do menu e das falas sem som.

## ATUAL (2026-12-05): tutorial dos dias 1 e 3

- **Navegação:** além do Esc, um clique que não apanha nenhuma ferramenta volta à secretária; clicar noutra ferramenta passa direto para ela; na rua só Esc.
- **Feito:** dia 1 guiado pela Sara (11 passos, relógio parado, post de treino, "Saltar tutorial"), com o chefe a ligar só no fim; a partir do dia 3, três explicações que aparecem quando o jogador vai à janela, cortiça ou monitor. No monitor, uma moldura marca o cartão a clicar e depois só a barra da meta. Textos em `docs/data/feed_tutorial.json` (depois de os mudar: menu `Import Feed Content (v2)`).
- **Verificado:** 139 testes EditMode a passar; dia 1 e dicas do dia 3 percorridos em Play Mode (ações disparadas por script, não com o rato); "Saltar tutorial" e saltos do menu de dev.
- **Por fazer:** jogar o tutorial com o rato; o dono rever o texto do post de treino; novo playtest com uma pessoa de fora.

## ATUAL (2026-12-04): parte 3 (finais)

- **Feito:** seis finais, vista final da praça e cartão; metas novas (5, 8, 8, 12, 13); memes prendem mais; secção "Finais" no menu de dev (F1; F2 salta a vista da praça).
- **Verificado:** 134 testes EditMode a passar; simulação de 60 partidas por estratégia; dia 5 completo até ao cartão em Play Mode; finais vistos pelo menu de dev; "Recomeçar" volta ao menu.
- **Conhecido:** metas calibradas só com jogador automático; a manchete do dia 5 já não aparece; nos finais Despedido e Gentrificação a rua fica como estava.
- **Próximo:** playtest dos 5 dias com uma pessoa e recalibrar; rever textos.

## ATUAL (2026-12-04): parte 2, passo 3 (acontecimentos na rua)

- **Feito:** cada manhã a rua mostra o estado do bairro (PSP no dia 4, cartaz do fundo no dia 5, protesto, estores da mercearia, Letra Viva fecha ou resiste, praça cheia); as barras do monitor passam a ser o estado real; acontecimentos no menu de dev (F1, secção abaixo dos sinais, com scroll).
- **Corrigido pelo caminho:** o texto das placas ficava atrás delas (os nomes das lojas eram só uma faixa escura); apareciam cartazes de protesto sem haver protesto.
- **Verificado:** 131 testes EditMode a passar; calibração com 40 partidas por estratégia; acontecimentos vistos em Play Mode.
- **Conhecido:** o carro da PSP passa tapado pelas árvores nas pontas da rua; os acontecimentos só mudam de manhã, por isso o que se envia no dia 5 já não se vê na rua (fica para os finais).
- **Próximo:** parte 3 (finais); playtest dos 5 dias.

## ATUAL (2026-12-04): parte 2, passo 2 (os 6 sinais na rua)

- **Feito:** os 6 sinais do GDD veem-se na rua, ligados ao que cada um viu; vista próxima da praça (clicar na janela com os estores abertos); telemóvel aceso na mão de quem anda de cabeça baixa.
- **Corrigido pelo caminho:** os vídeos de fundo pesavam tanto como os enviados pelo jogador e podiam mostrar posts da história antes de chegarem ao tablet.
- **Verificado:** 129 testes EditMode a passar; calibração com 40 partidas por estratégia; poses vistas em Play Mode.
- **Menu de dev (F1):** secção "Sinais na rua" para montar cada um dos 6 sinais num dos 5 vizinhos e voltar aos sinais reais (só em builds de desenvolvimento).
- **Conhecido:** "fica em casa" é só ausência; visitar e discutir precisam de alguém na rua; os sinais só mudam no início de cada dia; duas pessoas no mesmo caminho podem sobrepor-se.
- **Próximo:** passo 3 (acontecimentos na rua e barras do monitor com o estado real).

## ATUAL (2026-12-04): parte 2, passo 1 (vizinhos na rua)

- **Feito:** vizinhos visíveis e a andar na rua (14: os 5 da app com disco de cor, 9 figurantes), behavior graphs na `Game.unity`, janela clicável.
- **Verificado:** 127 testes EditMode a passar; Play Mode com 14 graphs a decidir e captura da janela.
- **Conhecido:** da janela as pessoas são pequenas; os discos do Armando e da Leonor (cores escuras) notam-se pouco. O que o jogador faz ainda não muda nada na rua.
- **Próximo:** passo 2 (os 6 sinais), passo 3 (acontecimentos) e ligar as barras do monitor ao estado real.

## ATUAL (2026-12-04): arco da v1, parte 1 (texto)

- **Feito:** 6 posts novos (45 no total), posts fixos por dia em `feed_story.json` misturados com sorteados, falas do Valente sobre o bairro, manchete no cartão de fim de dia, livraria chamada Letra Viva nos posts.
- **Verificado:** 125 testes EditMode a passar (um novo garante os posts fixos em 20 sementes); cartão de fim de dia visto em Play Mode.
- **Por fazer:** o dono rever os textos; jogar os 5 dias; parte 2 (acontecimentos na rua) e parte 3 (finais).

## ATUAL (2026-12-03): rework da secretária (ramo `room-rework`, por commitar)

- **Feito:** telefone fixo com toque, cortiça (gostos; medos e irritações depois dos estores), monitor antigo com a Central de Feeds, tablet e tabuleiro "Quem é quem" (sugestão da app, luzes, botão TODOS, alavanca ENVIAR), calendário e relógio. Um post pode ir para vários vizinhos. Negócios e tensão só visuais. Detalhes e escolhas em `docs/DECISIONS.md` (2026-12-03).
- **Verificado:** compila sem erros; 124 testes EditMode a passar; Play Mode com cliques simulados (levantar um quadrado, TODOS, alavanca, atender o telefone, estores no dia 3) e capturas das vistas.
- **Por verificar:** a camada por cima do ecrã (cartão do dia, falas, resumo) não aparece nas capturas de câmara, não foi vista depois do rework; jogar os 5 dias seguidos à mão.
- **Conhecido:** `CorkBoard.prefab`, `CorkBoardView` e `CorkCard` ficaram sem uso. Metas ainda nas fáceis e temporárias (2, 3, 3, 4, 4). Vizinhos da rua continuam escondidos.
- **Próximo:** playtest da secretária; decidir se negócios e tensão passam a funcionar; recalibrar metas.

## ATUAL (2026-11-30): v2 no `main` com a UI e a arte do Guilherme

- **Feito:** o `main` antigo (v1) ficou na tag `v1-final`; o `ai` entrou no `main` (PR #1); o `improve` foi integrado no ramo `integrate/improve-ui` e adaptado ao v2, depois juntado ao `main`.
- **UI (2026-11-30, ramo `lcd-ui`):** tudo o que é do dia está dentro do LCD (`LcdOverlay`): aviso do telefone com "Atender", chamadas da Sara e do Valente com retrato por expressão, cartão do dia e resumo em papel, hora e avisos na barra de topo. A câmara vai sozinha para o LCD no início do dia e na chamada de fim de dia. O LCD usa a paleta e as fontes do Guilherme. Menu principal e pausa (Esc à secretária) continuam em ecrã inteiro.
- **Cortiça:** na parede esquerda (posição do v1), aparece ao dia 3, com vista de zoom (`ViewId.Board`). Ainda vazia: o caderno e as notas são da Fase 2.
- **Verificado:** compila sem erros; 122 testes EditMode a passar; Play Mode com menu, cartão do dia, falas com retratos, "Atender" e botão do resumo com clique real, pausa e cortiça ao dia 3 (capturas `docs/screenshots/v2_*.png`; o LCD captura-se lendo a `LCD.renderTexture`); consola sem erros novos.
- **Testar com rato no editor:** o `simulate_pointer` do MCP não chega ao `Mouse.current`; injetar com `InputSystem.QueueStateEvent` (premir numa chamada, largar noutra).
- **Conhecido:** o prefab da cortiça ainda mostra "0% percebido" e a dica do v1 ("clica nos vizinhos pela janela"); rever quando a cortiça do v2 for desenhada. A vista de zoom da cortiça usa a câmara do v1 e pode precisar de ajuste. Aviso antigo da fonte SF Pro no LCD.
- **Próximo:** Fase 2 (estores ao dia 3 e a rua, sinais visíveis, caderno e cortiça). O Guilherme passa a trabalhar a partir do `main`.

## ATUAL (2026-12-02): rua na `Game.unity` e estores a abrir

- **Feito:** `GameSceneBuilder` chama `StreetBuilder.Build` e a rua fica na mesma cena que a sala (atrás da janela), com sol e céu. Os estores são um `WindowBlinds` (as 26 réguas sobem e juntam-se debaixo da cabeça do estore). As falas do diálogo ganharam o campo opcional `action` (`feed_dialogue.json`); a fala do Dr. Valente do dia 3 tem `"openBlinds"`: `LcdOverlay.LineAction` avisa o `FeedGameController`, que leva a câmara à vista Janela, abre os estores e volta ao LCD. Dias seguintes começam com os estores abertos (deduzido das falas, sem número fixo).
- **Por fazer:** os vizinhos estão construídos mas escondidos (`Street/Dynamic/Neighbours` inativo): dependem da simulação v1 e do `NeighbourBehaviorDriver`, que a `Game.unity` ainda não tem. Ao ligar, ver o passo da Fase 2 acima. A construção do NavMesh da rua escreve avisos "TextMeshPro Mesh has invalid vertex data" (inofensivos, vêm dos letreiros).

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
