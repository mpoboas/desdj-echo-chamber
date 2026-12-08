# Plano: redesign v2 (Central de Feeds)

Fonte de design: `docs/GDD.md` (GDD v2) e `docs/GDD_Posts.md`. Antes de qualquer trabalho, ler ambos.
Regra: um sistema novo por dia de jogo; nada de código sem passar pela fase anterior jogável.

## Fase 0: Design (feito)

- [x] Diagnóstico do protótipo v1 (jogo ilegível, sem objetivo, "aprovar tudo" ganha)
- [x] GDD v2 com mecânica "dar um post a um vizinho" e Central de Feeds
- [x] 39 posts de exemplo com papéis (base, armadilha, ponte, pista, ruído)
- [x] Documentação atualizada (CLAUDE.md, DECISIONS.md, PROGRESS.md, banners nos docs legados)

## Referência visual (HTML)

`docs/prototypes/echo_chamber.html` e `central_feeds.html` são só referência visual da Central de Feeds (layout, cenas 2D, ritmo). Não são um passo do plano: o jogo faz-se em Unity, pela Fase 1.

## Fase 1: Núcleo mínimo (só dia 1, 3 vizinhos)

Objetivo: provar que o loop "dar post a alguém, ver a reação" é legível e agrada.

- [x] Modelo de dados novo: `FeedPost`, `FeedProfile`, `FeedContent` (Simulation/)
- [x] Dados: `docs/data/feed_posts.json` (39) e `feed_profiles.json` (5); menu `Import Feed Content (v2)`
- [x] `FeedSystem.Give/Discard` (destinatário escolhido pelo jogador)
- [x] Engagement por pessoa (interesse, inflamado, repetição) em `FeedSystem`
- [x] Efeitos escondidos + `Signal()` (6 sinais visíveis); falta ligar ao UtilityBrain/NPCs
- [x] Central de Feeds em UI Toolkit (`CentralFeedsView`, `FeedPhoneView`, `TileView`, `CentralFeedsView`, `UI/CentralFeeds.uss`), no LCD 16:9 da sala (cena `Game.unity`, menu `Build Game Scene (v2)`). Vídeos 2D em `Art/Videos/feed_*.mp4` (11 clips) com `FeedClipCatalog`. Cena `Feed.unity` e uGUI antiga apagadas
- [x] Reação visível: anel nos cartões, coração, comentários, "pousou o telemóvel" (simulação `FeedViewer`)
- [x] Arrastar post para vizinho ou lixo e clicar nos cartões: o rato real é apanhado em `FeedGameController.PollMouse` (painéis UI Toolkit em RenderTexture não recebem eventos do EventSystem). Verificado com estado de rato injetado (focar Armando, arrastar para o Tiago)
- [x] Testes: `FeedSystemTests` (13) e `FeedDayTests` (7) a passar (98 no total). `FeedDay`/`FeedCareer`: fila de posts, meta, avisos, despedido. Testes v1 ficam até o código v1 sair
- [x] Dia 1 jogável de ponta a ponta no `Game.unity`: cartão do dia, Sara, telefone a tocar (clicar no telefone ou em "Atender"), Valente, dia a correr, chamada de fim de dia, resumo e avisos, e passagem ao dia 2 (verificado com rato injetado; diálogos em `docs/data/feed_dialogue.json`)
- [x] Código v1 de apresentação removido (impressora, carimbos, alavanca, mesa de mistura, tubo, jornal, HUD e fluxo de turnos, CRT, builders e cena Main). Ficam a rua, os vizinhos, a simulação v1 e a cortiça para a Fase 2
- [ ] Playtest com alguém externo (3 a 5 minutos de dia 1)

## Fase 2: Os 5 dias

- [x] Telefone: colega Sara (tutorial) e Dr. Valente (meta e pressão): feito na Fase 1 (dia 1, e falas dos dias 2 a 5 em `docs/data/feed_dialogue.json`)
- [x] Estores da janela e revelação ao dia 3: abrem na chamada do Valente e mostram a rua
- [x] Vizinhos por etapas (Rosa, Armando, Tiago, depois Leonor, depois Hugo): feito na Fase 1
- [x] Os 6 sinais visíveis na rua (animações)
- [x] Cortiça desde o dia 1 com os gostos; medos e irritações a partir do dia 3. O caderno ficou de fora (rework da secretária)
- [ ] "Misturar" e posts-ponte (dia 4)
- [x] Avisos do chefe e seis finais (ver GDD secção 10)
- [ ] Playtest dos 5 dias

## Fase 3: Polimento

- [ ] Art bible de uma página (paleta, tipografia, referências Retro Story)
- [ ] UI da Central de Feeds e da secretária
- [x] Posts em vídeo (clips curtos em loop): feito na Fase 1, falta só regravar a mais resolução se for preciso
- [ ] Áudio (sons da secretária, estores e trânsito feitos a 2026-12-05; falta ouvir e afinar)
- [ ] Calibração dos dias (metas, duração, nº de posts de fundo)
- [ ] Build e documentação final
  - [x] GDD v3 (`docs/GDD_v3.md`, 2026-12-08)
  - [ ] Exportar o GDD v3 para PDF e build macOS final

## IA dos vizinhos com Unity Behavior (branch `ai`, 2026-11-27)

Objetivo: o Unity Behavior orquestra o ciclo de cada vizinho (esperar, reagir a um post, decidir, caminhar); a decisão e o contágio ficam em Simulation (C# puro). Ver `docs/AI.md`.

- [x] Commit "Dev menu" no `revamp` e branch `ai`
- [x] Instalar `com.unity.behavior` 1.0.16 (versão recomendada pelo editor 6000.6.1f1)
- [x] `NeighbourRoutine` em Simulation (ciclo extraído do `GameSimulation`, modo interno e externo)
- [x] Nós do Unity Behavior (`Scripts/Game/Behavior`) e driver que os corre por ordem
- [x] Graph `NeighbourBehavior.asset` gerado por menu
- [x] Cena de verificação `AiSandbox.unity` (rua + vizinhos, gerada por menu)
- [x] Testes novos (rotina, equivalência interno/externo)
- [x] Verificação: consola, testes EditMode, Play Mode com captura
- [x] `docs/AI.md`, DECISIONS, PROGRESS
- [x] Painel de demonstração da IA na `AiSandbox` (UI Toolkit) e guião para o professor
- [ ] Confirmar o debugger do Behavior Graph com o editor em primeiro plano

## Integração do `improve` (UI e arte do Guilherme) no v2 (2026-11-30)

Regra de UI: UI Toolkit dentro do LCD; uGUI + TextMeshPro no que fica por cima do ecrã (menus, pausa, legendas, retratos). Adaptação feita por nós (Miguel + Claude); o Guilherme passa a trabalhar a partir do `main`.

- [x] Tag `v1-final` no `main` antigo e `ai` levado para o `main` (PR #1)
- [x] Ramo `integrate/improve-ui` com merge do `improve`: ficheiros v1 ficam apagados, assets (retratos, fontes TMP, sprites, logo, fundo) entram como estão
- [x] Compila e 122 testes a passar; `PauseMenuView`, `SpeakerPortrait` e `PaperCard` estacionados atrás de `#if ECHO_V1_UI_PENDING_PORT`
- [x] Repor `SubtitleView` e `OverlayView` do `improve` (não dependem do v1; os prefabs voltam a ligar-se) e desestacionar `SpeakerPortrait` e `PaperCard`
- [x] `ScreenHud` (uGUI) com a mesma API do `FeedHud` (toque, chamadas, cartão do dia, resumo): chamadas nas legendas do `Subtitles.prefab`, cartão do dia e resumo em `PaperCard` no `Overlay.prefab`; o `FeedHud` (UI Toolkit) sai
- [x] Retratos nas chamadas: campo `mood` opcional em `FeedLine` (dados em `feed_dialogue.json`), `SpeakerPortrait` com expressões por nome (Valente = chefe, Sara = colega)
- [x] `HudView` v2: dia e hora, avisos, som, voltar à secretária; sem coesão, tensão nem bairro percebido (pilar)
- [x] Menu principal no arranque (o dia só começa em "Novo Jogo"); recomeçar volta ao menu
- [x] Menu de pausa no Esc (esconde HUD e legendas, pausa vídeos e tempo); `CameraRig` volta a usar `PauseMenuView.IsOpen`
- [x] `GameSceneBuilder` instancia os prefabs de UI (HUD, Subtitles, Overlay, MainMenu, PauseMenu, Tooltip) e um EventSystem
- [x] Cortiça: `CorkBoard.prefab` na sala v2, escondida até ao dia 3 (vazia até haver caderno; o sistema de notas é da Fase 2)
- [x] Apagar o que ficar sem uso (`Slip.prefab`, `CRTScreen.prefab`, `CrtPlace*`, `FeedHud`, estilos `hud-*`) e o `#if`
- [x] Compilar, testes, Play Mode do dia 1 com capturas
- [x] Merge de `integrate/improve-ui` no `main`

## UI do jogo dentro do LCD, com o estilo do Guilherme (2026-11-30)

Motivo: a UI de ecrã (HUD, legendas, cartões) sobrepunha-se ao LCD. Menu principal e pausa ficam em ecrã inteiro (não colidem).

- [x] `LcdOverlay` (UI Toolkit, dentro do painel do LCD): toque com "Atender", chamadas com retrato, cartão do dia e resumo em papel; mesma API do `ScreenHud`
- [x] Barra de topo do LCD com dia, hora e avisos
- [x] Zoom automático ao LCD no início de cada dia e na chamada de fim de dia
- [x] Retratos e logo passados ao controlador pelo `GameSceneBuilder`
- [x] Tirar do jogo `ScreenHud`, `HudView`, `HudGauge`, `SubtitleView`, `SubtitleItem`, `OverlayView`, `PaperCard` e os prefabs HUD, Subtitles e Overlay
- [x] `CentralFeeds.uss` com a paleta e as fontes do Guilherme (teal, creme, castanho, laranja; Rubik Mono One, Familjen Grotesk, JetBrains Mono), sem mudar layout nem lógica
- [x] Compilar, testes, Play Mode com capturas

## Rework da secretária (2026-12-03, ramo `room-rework`)

- [x] Monitor antigo com a Central de Feeds (meta, reações; negócios e tensão depois dos estores, só visual)
- [x] Tablet e tabuleiro "Quem é quem": sugestão da app, luzes, botão TODOS, alavanca ENVIAR
- [x] Telefone fixo, cortiça com gostos e depois medos e irritações, calendário e relógio
- [x] Testes de `Publish` e `Suggest`; 124 a passar
- [ ] Rever textos novos (medos, irritações, fala da Sara)
- [ ] Playtest dos 5 dias e recalibrar metas
- [x] Negócios e tensão passam a mostrar o estado real da rua (2026-12-04)

## Arco da v1 (2026-12-04)

- [x] Parte 1, texto: posts fixos e sorteados, posts novos, falas e manchetes
- [x] Parte 2: ligar os vizinhos e mostrar os acontecimentos na rua
  - [x] Passo 1: vizinhos a andar (modo livre, 5 com disco de cor, janela clicável)
  - [x] Passo 2: os 6 sinais ligados ao que cada um viu, com vista próxima da praça
  - [x] Passo 3: acontecimentos na rua e barras do monitor com o estado real
- [x] Parte 3: finais

## Tutorial (2026-12-05)

- [x] Dia 1: cada ferramenta, com post de treino
- [x] Dia 3: o que há de novo, explicado quando o jogador vai ver
- [x] Clicar fora da ferramenta volta à secretária
- [ ] Jogar o tutorial à mão, com o rato
- [ ] Playtest com uma pessoa que não conheça o jogo
- [x] Commit do ramo `room-rework` (`94681c3`, 2026-12-05)

## Vídeos da entrega final (2026-12-07)

- [x] Ferramenta de captura `TrailerCapture` (câmara por planos JSON, fotogramas a 1080p30 em `Recordings/`)
- [x] Promo de 30 s, primeira versão: 12 planos, legendas, música sintetizada (`docs/videos/`)
- [x] Rever o promo com o dono (aprovado; a versão do Guilherme de 2026-12-07 não mexe na sala)
- [ ] Demo de gameplay (máx. 2 min): gravada pelo dono

## Notas

- O código v1 (impressora, carimbos, alavanca, mesa de mistura, jornal) é removido por fases, não de uma vez. O que não for usado na fase corrente pode ficar até a fase 2.
- A simulação (utilidade, contágio, NavMesh) mantém-se. É a feature de IA da cadeira.
- ScopeDocument (D1) já foi entregue e descreve o design v1. A entrega D2.1/D3.1 deve usar o GDD v2.
