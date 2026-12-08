# Registo de alterações ao GDD

Serve para escrever o **GDD v3** (versão final, entrega de 07/12/2026) sem esquecer nada. Parte do GDD v1 que foi entregue no 2.2 e regista tudo o que mudou desde então, com a data, o motivo e o estado (feito no Unity ou só desenhado).

- **Versões:** GDD v1 = `docs/GDD_v1.pdf`, entregue no 2.2 a 11/11/2026 (por dentro diz "versão 0.1"); GDD v2 = `docs/GDD.md`, em curso; GDD v3 = versão final.
- **Base:** o GDD v1. Descreve o **design v1** (impressora, carimbos, mesa de mistura, 3 dias x 3 turnos, 14 vizinhos).
- **Design em vigor:** `docs/GDD.md` (GDD v2, **design v2**, Central de Feeds, 5 dias). É a fonte da verdade do design e tem prioridade sobre o PDF.
- **Detalhe de cada decisão:** `docs/DECISIONS.md`. Aqui fica só o resumo e o que muda no GDD.

**Regra:** sempre que uma decisão alterar algo que o GDD descreve (mecânica, conteúdo, números, arquitetura, âmbito), acrescentar uma linha ao registo cronológico (secção 2) e atualizar a tabela da secção 1.

Estados: **Feito** (implementado e verificado no Unity), **Parcial**, **Desenho** (decidido no `docs/GDD.md`, ainda por implementar), **Mantém-se** (o texto do GDD v1 continua certo).

## 1. O que muda em cada secção do GDD v1

| Secção do GDD v1 | Estado | O que o GDD v3 deve dizer | Fonte |
|---|---|---|---|
| 1.1 High concept | Desenho | Primeiro dia de trabalho numa empresa de tecnologia do Porto. O jogador escolhe o que cada vizinho vê no telemóvel (algoritmo estilo TikTok). O chefe quer tempo na app. Sai a "Vizinhança", os carimbos e as metas de receita. | GDD §1 |
| 1.2 Invisible Systems | Desenho | O sistema invisível passa a ser o algoritmo: o que prende (inflamado, o que a pessoa já pensa) é o que a fecha, irrita e separa. O jogador descobre-o ao abrir os estores. | GDD §1, §5 |
| 1.3 Género e plataforma | Mantém-se | Duração passa a 12 a 15 minutos (5 dias). | GDD §9 |
| 1.4 Pilares | Parcial | Novos pilares: descobres, não és informado; cada post vai para alguém; o que prende é o que fere; uma coisa nova de cada vez; o que se vê na rua é a verdade. Mantêm-se interface diegética e valores em dados. Sai "lucro contra bairro" em forma de receita. | GDD §2, CLAUDE.md |
| 1.5 Influências | Parcial | Acrescentar TikTok/doomscroll e *Retro Story* (referência visual). | GDD §1, §12 |
| 2 Âmbito do protótipo | Desenho | Tabela nova: Fase 1 (dia 1, 3 vizinhos) feita; Fase 2 (5 dias, rua, sinais, caderno, finais) por fazer. | PLAN.md |
| 2.1 Critérios de aceitação | Desenho | Reescrever para o loop "dar post a alguém, ver a reação" e para os 5 dias. | GDD §4, §9 |
| 3.1 Ciclo de um turno | Feito (dia 1) | Sai o turno decidir/publicar/simular/jornal. Entra o loop: chega um post à secretária, arrasta-se para o feed de um vizinho ou para o lixo, a reação vê-se em menos de 5 s na Central de Feeds. Dia de 90 s, até 4 posts pendentes. | GDD §4, DECISIONS 2026-11-08 |
| 3.2 Ações do jogador | Feito | Arrastar post para vizinho ou lixo, focar um vizinho, atender o telefone, Esc volta à mesa. Saem carimbos A/O/N, mesa de mistura e alavanca. | GDD §4, §11 |
| 3.3 O que se vê e não vê | Parcial | Vê-se o doomscroll de cada vizinho (parar, coração, comentário, pousar o telemóvel) e, a partir do dia 3, a rua com 6 sinais fixos. Não se vê nenhum estado interno. | GDD §4, §5 |
| 3.4 Tensão e lucro | Desenho | Substituído por tempo na app (meta do Dr. Valente, só uma barra) contra bolha, agressividade e isolamento. Tensão e coesão deixam de ser metas visíveis. | GDD §5, §6 |
| 3.5 Crises visíveis | Desenho | Substituídas pelos 6 sinais visíveis na rua (fica em casa, cabeça baixa, discute na praça, evita um vizinho, visita e sorri, vai ao café). | GDD §5 |
| 3.6 Objetivos e finais | Parcial | 3 camadas de objetivo (imediato, do dia, da história). Falhar dá aviso; 3 avisos dão "Despedido" (feito). Finais novos: dividido, adormecido, cego, despedido, equilíbrio difícil (só "Despedido" feito). Saem as metas de 140/220/260 euros e os 5 finais v1. | GDD §6, §7, §10 |
| 4.1 Estados internos | Mantém-se | Os 6 estados e números continuam certos (verificado no `TuningConfig` a 2026-11-27). No v2 somam-se os efeitos escondidos bolha, agressividade e isolamento, e a energia/cansaço do feed. | GDD §5, PrototypeSpec |
| 4.2 Decisão por utilidade | Mantém-se + Feito | Fórmulas e desconto de 0,18 continuam certos. Acrescentar que o ciclo do vizinho é orquestrado por um behavior graph do Unity Behavior que chama o `UtilityBrain` (2026-11-27). | `docs/AI.md`, DECISIONS 2026-11-27 |
| 4.3 Contágio social | Mantém-se | 3,5% por segundo, mesmo local, fora de casa e do ecrã: continua certo. | ContagionSystem |
| 4.4 Entrega de um post | Parcial | No v1 a entrega é probabilística por categoria (`PostDelivery`). No v2 o jogador escolhe o destinatário e o engagement depende do interesse, do inflamado e da repetição (`FeedSystem`). A ligação do `FeedSystem` aos estados dos vizinhos da rua ainda não está feita. | GDD §5, PLAN.md Fase 1 |
| 4.5 Personalidades | Desenho | Os 5 vizinhos em destaque têm traços públicos (perfil) e escondidos (agressividade, abertura, necessidade social). As 6 personalidades v1 ficam nos figurantes. | GDD §5, §8 |
| 4.6 Métricas | Desenho | Tensão e coesão saem do ecrã do jogador. A empresa só mostra tempo na app. | GDD §2, §6 |
| 5 Visualização de dados | Parcial | O CRT com mapa sai. Entra a Central de Feeds num LCD 16:9 (feito). Cortiça (dia 3) e relatório final por fazer. Sai o jornal longo. | GDD §4, §11, DECISIONS 2026-11-08 |
| 6.1 Posts | Feito | 39 posts do jogador com tema, temperatura, papel e vizinhos (mais 8 de fundo), em vídeo 2D com texto por cima. Saem as 5 categorias com cor. | `docs/GDD_Posts.md`, `docs/data/feed_posts.json` |
| 6.2 Vizinhos | Parcial | 5 vizinhos em destaque que entram por etapas (Rosa, Armando, Tiago; Leonor ao dia 2; Hugo ao dia 4). Os outros ficam figurantes. | GDD §8 |
| 6.3 Locais | Mantém-se | Locais e passadeiras continuam na simulação; só se veem a partir do dia 3 (estores). | GDD §9 |
| 7.1 Sala de controlo | Feito | Secretária, LCD 16:9 (Central de Feeds), telefone, janela com estores, candeeiro. Saem impressora, carimbos, mesa de mistura, CRT, alavanca, tubo. Cortiça ao dia 3 (feita, vazia); caderno por fazer. | GDD §11, RoomV2Builder |
| 7.2 Controlos | Feito | Rato para tudo (arrastar, clicar, focar), Esc volta à mesa. Saem A/O/N e Espaço. | CLAUDE.md |
| 7.3 Fluxo de vistas | Feito | Clicar no LCD faz zoom; Esc volta. | PROGRESS |
| 8 História e personagens | Parcial | Sara (colega, ambígua) e Dr. Valente ao telefone (feitos no dia 1, falas dos 5 dias escritas). 5 dias com uma novidade por dia. Sai a história da livraria, boatos e fundo imobiliário. | GDD §8, §9, `docs/data/feed_dialogue.json` |
| 9 Arte e ambiente | Parcial | Contraste sala quente e analógica contra app limpa e fria. Art bible por fazer. Vídeos e textos dos posts gerados por nós. | GDD §12, DECISIONS 2026-11-08 |
| 10 Áudio | Mantém-se | Continua sintetizado em código; polimento por fazer. | PLAN.md Fase 3 |
| 11 Especificação técnica | Parcial | Acrescentar pacote Unity Behavior 1.0.16; UI do jogo em UI Toolkit dentro do LCD (RenderTexture); só o menu principal e a pausa em uGUI + TextMeshPro; VideoPlayer. | DECISIONS 2026-11-08, 2026-11-27, 2026-11-30 |
| 11.1 Arquitetura | Parcial | Acrescentar `NeighbourRoutine` (ciclo do vizinho em C# puro) e a camada `Scripts/Game/Behavior` (nós do graph e driver). Simulação v2 em `FeedSystem`, `FeedViewer`, `FeedDay`, `FeedCareer`. | `docs/AI.md` |
| 11.2 Dados e determinismo | Parcial | Conteúdo v2 em `docs/data/feed_*.json` (`FeedContent`). Determinismo também no Play Mode: os graphs correm por ordem fixa. | DECISIONS 2026-11-27 |
| 11.3 Testes | Parcial | 122 testes EditMode (2026-11-27). O `DebugTurnBot` saiu com o código v1; há um painel de desenvolvimento (`DevMenu`, F1) no editor. | PROGRESS |
| 12.1 Calendário | Desenho | Substituir M0 a M7 pelas Fases 0 a 3 do `PLAN.md`. | PLAN.md |
| 12.2 Divisão de tarefas | Por rever | A UI do Guilherme (feita sobre o v1) é integrada no v2 pelo Miguel; confirmar com o grupo a divisão a partir daqui. | DECISIONS 2026-11-30 |
| 12.3 Riscos | Desenho | Novos riscos: escrita de posts, legibilidade de 5 feeds, 6 sinais a 1 metro de câmara, equilíbrio engagement contra dano. | GDD §14 |
| 12.4 Decisões em aberto | Desenho | Calibração dos dias e posts de fundo por minuto (só com o jogo a correr). | GDD §16 |
| 13 Um turno em um minuto | Desenho | Reescrever como "um post em um minuto" com o loop v2. | GDD §4 |
| 14 Anexos | Parcial | Acrescentar `docs/GDD.md`, `docs/GDD_Posts.md`, `docs/AI.md`, este registo. Tirar `docs/UnityPortPlan.md` e `docs/BALANCE.md` (removidos a 2026-11-27). | DECISIONS 2026-11-27 |

## 2. Registo cronológico

| Data | Alteração | Secções do GDD v1 | Estado | Detalhe |
|---|---|---|---|---|
| 2026-11-06 | Pressão do chefe: falhar a meta de receita impõe posts no dia seguinte (v1). | 3.6, 8 | Abandonado no v2 | DECISIONS |
| 2026-11-06 | Tinta do carimbo OCULTAR limitada e autores silenciados ficam ressentidos, com reação visível "Silenciado" (v1). | 3.2, 5 | Abandonado no v2 | DECISIONS |
| 2026-11-06 | "Bairro percebido" passa a contar para o final "Equilíbrio raro" (o GDD v1 diz que não conta) (v1). | 3.6 | Abandonado no v2 | DECISIONS |
| 2026-11-07 | 15 posts-dilema cujo efeito não se adivinha pela categoria (v1). | 6.1 | Abandonado no v2 | DECISIONS (rascunho removido a 2026-11-27, no git em `d8b14ca`) |
| 2026-11-08 | **Pivot para o design v2** após playtest: o jogador escolhe o destinatário de cada post, Central de Feeds, algoritmo estilo TikTok, 5 dias, uma novidade por dia, 3 a 5 vizinhos em destaque. | todas | Fase 1 feita | GDD v2, DECISIONS |
| 2026-11-08 | Saem impressora, carimbos, alavanca, mesa de mistura, jornal longo, categorias com cor, tinta, tensão e coesão como números visíveis. Ficam sala, telefone, janela (estores), cortiça (dia 3), Dr. Valente; entra a Sara. | 3, 5, 7 | Feito | DECISIONS |
| 2026-11-08 | Falhar nunca acaba o jogo: aviso do chefe; 3 avisos dão "Despedido". | 3.6 | Feito | DECISIONS, `FeedCareer` |
| 2026-11-08 | Central de Feeds num LCD 16:9: um telemóvel em foco e cartões pequenos para os outros. | 5, 7.1 | Feito | DECISIONS |
| 2026-11-08 | Posts em vídeo: 11 clips 2D em loop com o texto por cima (revoga o "adiado" do GDD §15). | 6.1, 9 | Feito | DECISIONS |
| 2026-11-08 | Cansaço dos vizinhos: sem posts que interessem, pousam o telemóvel e deixam de contar tempo na app. | 3.1, 4 | Feito | DECISIONS, `FeedTuning` |
| 2026-11-08 | Até 4 posts pendentes na secretária; dia de 90 s; meta só como barra; metas por dia em minutos (por calibrar). | 3.1, 3.6 | Feito | DECISIONS |
| 2026-11-08 | UI em UI Toolkit numa RenderTexture; o rato é lido à mão. | 11 | Feito | DECISIONS |
| 2026-11-27 | Painel de desenvolvimento (`DevMenu`, F1) para saltar dias e acelerar o jogo no editor. Só ferramenta, não muda o jogo. | 11.3 | Feito | commit "Dev menu" |
| 2026-11-27 | IA dos vizinhos orquestrada pelo Unity Behavior: graph por vizinho (andar, reagir a post, decidir pelo `UtilityBrain`, esperar); decisão e contágio continuam em C# puro; comportamento igual ao anterior (provado). | 4.2, 11, 11.1 | Feito (cena `AiSandbox`) | DECISIONS, `docs/AI.md` |
| 2026-11-27 | Painel de demonstração da IA na cena `AiSandbox` (ramo do graph, estados escondidos, utilidade, rota, NavMesh, contágio). Ferramenta para explicar a IA, não faz parte do jogo. Pode entrar no GDD v3 como "como se demonstra a feature de IA". | 4, 5 | Feito (cena `AiSandbox`) | DECISIONS, `docs/AI.md` 8b |
| 2026-11-30 | UI de ecrã (menu principal, pausa, legendas com retratos do Valente e da Sara, HUD, cartões de papel) em uGUI + TextMeshPro, com a arte e as fontes do Guilherme; o LCD continua em UI Toolkit. | 9, 11 | Feito | DECISIONS 2026-11-30 |
| 2026-11-30 | UI do dia passa para dentro do LCD (chamadas com retrato, cartão do dia, resumo, toque, hora e avisos) e o LCD adota a paleta e as fontes do Guilherme; menus ficam em ecrã inteiro. | 9, 11 | Feito | DECISIONS 2026-11-30 |
| 2026-12-03 | Rework da secretária: monitor antigo, tablet com tabuleiro "Quem é quem" e alavanca, telefone fixo, cortiça, calendário e relógio. Substitui o LCD único e o arrastar do post. | 3.1, 3.2, 5, 7 | Feito | DECISIONS 2026-12-03 |
| 2026-12-03 | Cada post vai para um ou vários vizinhos; a app pré-levanta metade com base nos gostos. | 3.2, 4.4 | Feito | DECISIONS, `FeedDay` |
| 2026-12-03 | Cortiça desde o início com os gostos; medos e irritações depois dos estores. | 5 | Feito (textos por rever) | `feed_profiles.json` |
| 2026-12-03 | Estabilidade dos negócios e tensão voltam ao monitor depois dos estores. | 3.4, 4.6 | Só visual | DECISIONS |
| 2026-12-04 | Volta o arco da v1 (terreno, livraria Letra Viva, assaltos, fundo) nos 5 dias; 45 posts. Corrige a nota de que a história tinha saído. | 6.1, 8 | Feito (texto) | DECISIONS 2026-12-04, `feed_story.json` |
| 2026-12-04 | Posts do dia: 2 ou 3 fixos pela história, os restantes sorteados. | 6.1 | Feito | `FeedDay` |
| 2026-12-04 | O jornal volta como uma manchete no cartão de fim de dia. | 3.1, 5 | Feito | DECISIONS |
| 2026-12-04 | A rua do jogo passa a ter os vizinhos a viver sozinhos (simulação em modo livre): 5 identificados por cor e 9 figurantes. | 4, 6.2 | Passo 1 feito | DECISIONS 2026-12-04 |
| 2026-12-04 | Os 6 sinais passam a ver-se na rua, com vista próxima da praça; "sorri" é representado por aceno e conversa. | 5, 6.2 | Feito | DECISIONS 2026-12-04 |
| 2026-12-04 | Os vídeos de fundo pesam muito menos do que os posts enviados pelo jogador e não incluem posts da história. | 5, 6.2 | Feito | DECISIONS 2026-12-04 |
| 2026-12-04 | A rua mostra acontecimentos da história (PSP, cartaz do fundo, protesto, mercearia, Letra Viva, praça cheia) conforme o que o bairro viu. | 5, 6.2 | Feito | DECISIONS 2026-12-04 |
| 2026-12-04 | Negócios e tensão no monitor passam a mostrar o estado real da rua. | 4, 11 | Feito | DECISIONS 2026-12-04 |
| 2026-12-04 | Finais refeitos: seis, avaliados por estado do bairro, avisos e tempo à janela; vista da praça e cartão. | 5, 7, 10 | Feito | DECISIONS 2026-12-04 |
| 2026-12-04 | Metas passam a 5, 8, 8, 12, 13; memes e desporto enviados prendem mais tempo. | 6, 9 | Feito, falta playtest | DECISIONS 2026-12-04 |
| 2026-12-05 | Tutorial guiado pela Sara no dia 1 (cada ferramenta, com post de treino) e no dia 3 (o que há de novo, só quando o jogador vai ver cada coisa). O chefe só liga depois do tutorial. | 8, 9 | Feito, falta playtest | DECISIONS 2026-12-05 |
| 2026-12-05 | Clicar fora da ferramenta volta à secretária (além do Esc). | 11 | Feito | DECISIONS 2026-12-05 |
| 2026-12-06 | Os sinais (menos cabeça baixa) e os acontecimentos da rua têm som. | 10 | Feito | DECISIONS 2026-12-06 |
| 2026-12-06 | Na rua, passar o rato num utilizador da app mostra o nome. | 11 | Feito | DECISIONS 2026-12-06 |
| 2026-12-05 | Sons da secretária e dos estores, e trânsito que abafa dentro do escritório. | 10 | Feito | DECISIONS 2026-12-05 |
| 2026-12-07 | Fim de dia em dois momentos: cartão da meta e, ao avançar, jornal dobrado (título e texto curto) sobre um fundo escuro. | 5, 11 | Feito | DECISIONS 2026-12-07 |
| 2026-12-08 | GDD v3 escrito (`docs/GDD_v3.md`). Fica registado que os avisos só levam ao despedimento: o chefe a escolher posts (GDD v2 §7) não foi feito. O relatório final com gráfico do v1 é substituído pela vista final da praça. | todas | Feito | DECISIONS 2026-12-08 |

## 3. Notas para escrever o GDD v3

- A estrutura do GDD v1 (capítulos 1 a 14) pode manter-se; o conteúdo dos capítulos 1, 2, 3, 5, 6, 7, 8 e 13 vem quase todo do `docs/GDD.md`.
- O capítulo 4 (IA) é o que mais se aproveita do GDD v1: números certos, falta acrescentar o Unity Behavior e a ligação aos efeitos do v2. Base de texto: `docs/AI.md`.
- No controlo de versões do GDD v3 pôr três linhas: v1 (entregue no 2.2), v2 (pivot para o design v2), v3 (entrega final).
- Antes de escrever, confirmar nesta tabela tudo o que está em "Desenho" ou "Parcial": só descrever como feito o que estiver implementado.
