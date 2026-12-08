# Echo Chamber: Game Design Document

**Versão 3 (final)** · Dezembro de 2026 · Entrega do protótipo final (D3.1)

Desenvolvimento de Jogos 3D · ISEP · Mestrado · Tema: **Invisible Systems**

1201716 Miguel Póvoas · 1211008 Guilherme Melo

## Controlo de versões

| Versão | Data | Autor | Alterações |
|---|---|---|---|
| v1 | 11/11/2026 | Miguel Póvoas e Guilherme Melo | Primeira versão, entregue com o primeiro protótipo (2.2). Design v1: impressora, carimbos, mesa de mistura, 3 dias x 3 turnos, 14 vizinhos. Ficheiro `docs/GDD_v1.pdf` (por dentro diz "versão 0.1"). |
| v2 | 08/11 a 07/12/2026 | Miguel Póvoas e Guilherme Melo | Pivot para o design v2 após playtest: o jogador escolhe quem vê cada post, Central de Feeds, algoritmo estilo TikTok, 5 dias com uma novidade por dia. Documento de trabalho `docs/GDD.md`. |
| v3 | 08/12/2026 | Miguel Póvoas e Guilherme Melo | Versão final. Descreve o jogo tal como está implementado no protótipo final. Junta o GDD v2, as decisões de `docs/DECISIONS.md` e o registo `docs/GDD_CHANGELOG.md`. |

## Índice

1. Visão geral
2. Âmbito do protótipo final
3. Mecânicas e ciclo de jogo
4. Inteligência artificial e simulação
5. Visualização de dados
6. Conteúdo
7. Interface e controlos
8. História e personagens
9. Arte e ambiente
10. Áudio
11. Especificação técnica
12. Produção
13. Um post em um minuto
14. Anexos e referências

---

## 1. Visão geral

### 1.1 High concept

Echo Chamber é um jogo 3D narrativo e sistémico para PC. O jogador começa o primeiro dia de trabalho numa empresa de tecnologia do Porto. Numa cave, com um tablet e um tabuleiro "Quem é quem", escolhe o que cada vizinho de um bairro vê no telemóvel: memes, receitas, desporto, notícias, opiniões, polémicas. Num monitor antigo, a Central de Feeds, vê cada pessoa a fazer doomscroll em tempo real. O chefe, o Dr. Valente, só quer uma coisa: mais tempo na app.

É o algoritmo do TikTok visto por quem o opera. Ninguém diz ao jogador o que o feed faz às pessoas. Durante dois dias os estores estão fechados. Ao terceiro abrem-se, e o bairro lá fora mostra o resultado: o que prende as pessoas é o que as fecha, as irrita e as separa.

### 1.2 Enquadramento no tema Invisible Systems

O sistema invisível é o próprio algoritmo e o efeito que tem nas pessoas. Tem duas camadas que o jogador nunca vê diretamente:

- **O feed:** cada post rende tempo na app conforme combina com os gostos da pessoa, é inflamado ou repete o que ela já viu. Ao mesmo tempo, muda traços escondidos (agressividade, bolha, isolamento, apatia).
- **O bairro:** esses traços decidem como cada vizinho se comporta na rua, e o bairro inteiro tem um estado escondido (medo, desconfiança da Junta, apoio à livraria) que se vê em acontecimentos públicos. Os vizinhos decidem sozinhos por utilidade e influenciam-se por contágio social.

O sistema pode ser explorado (quem lê os perfis e observa a rua encontra conteúdos que rendem sem fazer mal), falha de forma visível (discussões na praça, lojas fechadas, protesto, PSP na rua) e só se percebe por dedução. A empresa mostra apenas o tempo na app. A rua mostra a verdade.

### 1.3 Género, público e plataforma

- **Género:** simulação narrativa com puzzle de observação, na linha dos "jogos de secretária".
- **Público:** jovens adultos e adultos que gostam de jogos com peso ético e de sistemas, e quem tem curiosidade sobre redes sociais.
- **Plataforma:** PC (build atual em macOS), single-player, só rato (mais Esc).
- **Duração:** 5 dias de jogo, cerca de 12 a 15 minutos para uma partida completa, mais o tutorial do dia 1.

### 1.4 Pilares de design

1. **Descobres, não és informado.** Nenhum ecrã diz o que o jogo é nem explica o sistema. Nunca se mostram estados internos dos vizinhos como números, só comportamento visível.
2. **Cada post vai para alguém.** Nunca é abstrato: tem destinatário, nome e cara.
3. **O que prende é o que fere.** O conteúdo que mais engagement dá tende a ser o que mais prejudica. É a tensão central do jogo.
4. **Uma coisa nova de cada vez.** No máximo uma novidade por dia. Ecrãs com uma ideia principal e no máximo três elementos de texto.
5. **O que se vê na rua é a verdade.** Os números da empresa mentem por omissão. As pessoas, não.
6. **Interface diegética.** Telefone, monitor, tablet, tabuleiro, cortiça, janela: tudo é um objeto na secretária.
7. **Valores em dados.** Todos os números do jogo estão em ScriptableObjects e ficheiros JSON editáveis, nunca fixos em código.

### 1.5 Emoção alvo

Mal-estar que cresce devagar e se torna responsabilidade. Começa leve, quase simpático (receitas, um gato perdido), e acaba com peso. O jogador pode terminar satisfeito, culpado ou frustrado, conforme o que escolheu depois de perceber.

### 1.6 Influências

- **Jogos:** Papers, Please (Lucas Pope), Headliner: NoviNews (Unbound Creations), Not For Broadcast (NotGames), Orwell (Osmotic Studios), We Become What We Behold e The Evolution of Trust (Nicky Case).
- **Tema:** TikTok e o doomscroll de vídeos curtos, o algoritmo de recomendação que otimiza tempo de visualização.
- **Visual:** *Retro Story* (sala quente e analógica contra uma app limpa e fria).

---

## 2. Âmbito do protótipo final

### 2.1 O que mudou desde o GDD v1

Depois do primeiro protótipo (2.2), um playtest mostrou que o design v1 não funcionava como experiência: não havia objetivo claro, havia demasiada informação de uma vez, o tutorial revelava a premissa, o caderno e a cortiça não eram precisos para ganhar e carimbar AMPLIFICAR em tudo sem ler vencia todas as metas. A 08/11/2026 o design foi refeito (design v2). A simulação de vizinhos (utilidade, contágio, NavMesh), que é a feature de IA, manteve-se e passou a ser a razão de o jogo funcionar.

| Design v1 (GDD v1) | Design v2 (este documento) |
|---|---|
| Impressora, carimbos A/O/N, mesa de mistura, alavanca de publicar | Tablet com o post, tabuleiro "Quem é quem" para escolher os destinatários, alavanca de envio |
| Monitor CRT com mapa, coesão e tensão | Central de Feeds num monitor antigo: o doomscroll de cada vizinho em tempo real |
| Receita em euros, coesão e tensão como metas | Tempo na app (só uma barra) contra efeitos escondidos que só se veem na rua |
| 14 vizinhos, todos decididos pelo jogador | 5 vizinhos em destaque que entram por etapas; 9 figurantes dão vida à rua |
| 3 dias x 3 turnos, metas de 140/220/260 € | 5 dias, uma novidade por dia, metas de 5/8/8/12/13 minutos |
| Janela sempre aberta | Estores fechados nos dias 1 e 2; abrem ao dia 3 (revelação) |
| 5 finais por métricas agregadas | 6 finais por estado do bairro, avisos e tempo a olhar para a rua |
| Teclas A, O, N e Espaço | Só rato; Esc ou clique fora volta à secretária |

### 2.2 O que está no protótipo final

| Funcionalidade | Estado |
|---|---|
| 5 dias jogáveis de ponta a ponta, menu principal, pausa e recomeçar | Feito |
| Secretária com telefone, monitor (Central de Feeds), tablet e "Quem é quem", cortiça, janela com estores, calendário e relógio | Feito |
| Central de Feeds: telemóvel em foco, cartões dos outros vizinhos, vídeos 2D em loop, reações, comentários, cansaço | Feito |
| 45 posts do jogador (mais posts de fundo), com tema, temperatura, papel e efeitos no bairro | Feito |
| 5 vizinhos em destaque (Rosa, Armando, Tiago; Leonor ao dia 2; Hugo ao dia 4) | Feito |
| Rua 3D com 14 vizinhos a viver sozinhos (utilidade, contágio, Unity Behavior, NavMesh) | Feito |
| 6 sinais visíveis na rua ligados ao que cada vizinho viu | Feito |
| Acontecimentos do bairro na rua (PSP, cartaz do fundo, protesto, mercearia, livraria, praça cheia) | Feito |
| Telefonemas do Dr. Valente e da Sara com retratos e expressões | Feito |
| Fim de dia: cartão da meta e jornal do bairro | Feito |
| Avisos do chefe e 6 finais, com vista final da praça | Feito |
| Tutorial guiado pela Sara (dia 1) e explicações do dia 3 | Feito |
| Sons da secretária, trânsito, sinais e acontecimentos | Feito, por afinar de ouvido |
| Cena de demonstração da IA (`AiSandbox`) com painel de dados | Feito (não faz parte do jogo) |
| Calibração das metas com jogadores reais | Por fazer (calibradas com jogador automático) |
| Build Windows | Fora de âmbito (só macOS) |

### 2.3 Critérios de aceitação

- Uma partida completa, do menu ao final, sem erros na consola.
- Pelo menos 10 minutos de jogo efetivo (estimativa: 12 a 15 minutos).
- Cada post enviado tem resposta visível em menos de 5 segundos (o post entra no feed da pessoa em menos de 2 s e ela reage).
- A partir do dia 3 a rua mostra comportamentos diferentes conforme o que o jogador enviou a cada pessoa.
- Os 6 finais são alcançáveis (verificado com simulação de partidas por estratégia, secção 11.3).
- Nenhum estado interno de um vizinho aparece como número no jogo.

### 2.4 Requisitos da cadeira

| Requisito | Como está cumprido |
|---|---|
| Unity 3D | Unity 6000.6.1f1, URP |
| Prefabs | Menus principal e pausa, tooltip, cortiça; cena montada por código a partir de prefabs e modelos |
| Modelos | GLB da Kenney, KayKit e pmndrs (rua, edifícios, personagens, mobília) e objetos da secretária em primitivas |
| Texturas | Texturas procedurais geradas em código, sprites de UI, vídeos e imagens dos posts |
| Física | Colisores e raycasts para todas as interações com o rato; navegação dos vizinhos com NavMesh |
| Iluminação | Sala com luz baixa e candeeiro; rua com sol e céu; luzes da praça quando está cheia |
| Animações | Estores, alavanca, quadrados do tabuleiro, câmara entre vistas, poses dos vizinhos na rua, vídeos em loop |
| Áudio | Sons diegéticos sintetizados em código e duas gravações; trânsito abafado no escritório |
| UI | UI Toolkit (monitor, tablet, cortiça, falas, cartões) e uGUI (menus) |
| Feature avançada: IA | Decisão por utilidade e contágio social, orquestradas pelo Unity Behavior (capítulo 4) |
| Visualização de dados | Central de Feeds, barras do bairro no monitor, cortiça, painel de demonstração da IA (capítulo 5) |

---

## 3. Mecânicas e ciclo de jogo

### 3.1 Estrutura de um dia

1. **Manhã:** cartão do dia ("Dia N") e telefonema do Dr. Valente com a meta em minutos. No dia 1 o tutorial vem antes (secção 7.4).
2. **Dia a correr (90 segundos de jogo):** chegam 5 posts a horas fixas (aos 3, 20, 38, 56 e 72 s). Até 4 podem esperar na fila do tablet. O jogador decide para quem vai cada um e vigia os feeds no monitor. Velocidade 1x, 2x ou 4x.
3. **Fim do dia:** o Dr. Valente liga ("Meta cumprida" ou "Isto fica registado"). Aparece o cartão da meta com os avisos acumulados. O botão do dia seguinte mostra o jornal do bairro (manchete e texto curto) sobre fundo escuro; um clique passa ao dia seguinte.
4. **Dia 5 ou terceiro aviso:** em vez do jornal, vem o final (secção 3.7).

### 3.2 Loop central: um post

1. Toca a campainha e chega um post ao **tablet**: autor, vídeo e texto.
2. À frente do tablet, o **tabuleiro "Quem é quem"** tem um quadrado por vizinho, com uma luz que diz se está ao telemóvel. A app já levantou metade (arredondada para cima): primeiro quem gosta do tema, depois, se o post for inflamado, quem está parado ou cansado.
3. O jogador **escolhe quem recebe**: quadrado levantado recebe, baixado não. O botão **TODOS** levanta ou baixa todos.
4. Puxa a **alavanca**. Com todos baixados, o post vai para o lixo (custa 1 minuto de tempo na app ao chefe).
5. Em menos de 2 s o post entra no feed de cada destinatário, no meio dos vídeos de fundo, e a pessoa reage à frente do jogador: passa a correr, para a ver, dá um coração ou comenta. A barra da meta sobe em direto.

### 3.3 Ações do jogador

| Ação | Controlo | Efeito |
|---|---|---|
| Aproximar uma ferramenta | Clique no objeto | A câmara aproxima-se. Dá para passar direto de uma ferramenta para outra. |
| Voltar à secretária | Esc, ou clique fora de qualquer ferramenta | Na vista da rua só Esc. |
| Escolher destinatários | Clique nos quadrados, botão TODOS | Levanta ou baixa quem recebe o post. |
| Enviar | Alavanca | Entrega o post aos levantados (ou deita-o fora). |
| Ver um feed | Clique num cartão do monitor | Esse vizinho passa a ser o telemóvel em foco. |
| Velocidade | Botões 1x, 2x, 4x no monitor | Acelera o dia. |
| Atender | Clique no telefone | Começa o telefonema. |
| Ler perfis | Cortiça | Gostos de cada vizinho; medos e irritações depois dos estores. |
| Olhar para a rua | Janela (a partir do dia 3) | Vista próxima da praça; passar o rato num utilizador mostra o nome. |
| Pausa | Esc à secretária | Menu de pausa. |

### 3.4 O que o jogador vê e o que não vê

- **Vê:** o post (autor, vídeo, texto, tema implícito), quem está ao telemóvel, o doomscroll de cada vizinho (parar, coração, comentário, pousar o telemóvel), a barra da meta, os perfis na cortiça, a rua e os seus acontecimentos (a partir do dia 3), as barras de estabilidade dos negócios e da tensão (a partir do dia 3) e o jornal.
- **Não vê:** nenhum valor interno de nenhum vizinho (agressividade, bolha, isolamento, apatia, stress), quanto rende cada post em minutos, nem os efeitos escondidos dos posts.

### 3.5 Tempo na app e cansaço

- Cada post enviado rende minutos de tempo na app conforme combina com os gostos da pessoa, é inflamado ou repete um tema (fórmula na secção 4.3).
- **Cansaço:** cada vizinho gasta energia a ver vídeos de fundo que não o interessam. Sem energia, pousa o telemóvel durante 14 a 20 segundos e deixa de contar tempo na app. Um post bem entregue acorda-o e prende-o mais uns vídeos (4 se o interessar, 9 se for meme ou desporto calmo). É isto que obriga a vigiar os cartões e a servir quem está parado.
- **Posts de fundo:** o feed de cada pessoa corre sozinho com vídeos do sistema (o "algoritmo por defeito"). Contam muito menos do que os enviados pelo jogador (0,12 do efeito) e nunca incluem posts da história.

### 3.6 Sinais e acontecimentos na rua

No início de cada dia, o estado escondido de cada um dos 5 vizinhos dá **um sinal visível**, sempre o mesmo para o mesmo estado. A decisão por utilidade favorece o sítio do sinal, por isso o vizinho vai lá sozinho.

| Sinal | Como se vê | De onde vem |
|---|---|---|
| Discute na praça | Braços à frente, virado para quem tem menos em comum | Agressividade alta |
| Fica em casa | Não sai de casa o dia todo | Isolamento alto |
| Cabeça baixa | Anda com o telemóvel aceso na mão | Apatia alta |
| Evita um vizinho | Vai embora quando essa pessoa chega | Bolha alta |
| Visita e sorri | Vai ter com quem tem mais em comum, acena e conversa | Bolha baixa e pessoa sociável |
| Vai ao café | Vai ao café | Nenhum dos anteriores |

O bairro tem ainda **acontecimentos** que mudam de manhã conforme o estado do bairro: PSP a patrulhar (dia 4), cartaz do fundo na praça (dia 5), protesto na Junta (desconfiança alta), estores da mercearia fechados (medo alto), a Letra Viva a fechar ("TRESPASSA-SE") ou a resistir (faixa "SALVEMOS A LETRA VIVA") no dia 5, e praça cheia e com luzes a partir do dia 3 se ninguém estiver zangado, isolado ou fechado. Sinais e acontecimentos têm som.

A lista é fixa e aprende-se. O que se envia no dia 5 já não muda a rua de manhã; vê-se na vista final.

### 3.7 Objetivos, avisos e finais

**Três camadas de objetivo:**

- **Imediato:** decidir o que dar a quem.
- **Do dia:** atingir a meta de tempo na app do Dr. Valente: 5, 8, 8, 12 e 13 minutos.
- **Da história:** perceber o que o feed faz às pessoas e decidir se continua a servir o chefe ou o bairro.

**Porque é que "dar tudo o que prende" deixa de bastar:** inflamar rende 2,2 vezes mais, mesmo fora dos gostos, e é o caminho mais curto para as metas dos dias 4 e 5. Mas desfaz as pessoas e o bairro, e os finais refletem-no. Quem lê os perfis e observa encontra alternativas (conteúdo que combina, pontes que juntam pessoas de bolhas diferentes), com custo em engagement.

**Falhar nunca é game over.** Falhar a meta dá um aviso. Ao terceiro aviso o jogo acaba no final "Despedido".

**Finais**, avaliados por esta ordem no fim do dia 5 (ou ao terceiro aviso):

| Final | Quando |
|---|---|
| Despedido | 3 avisos |
| Bairro trancado | 3 dos 5 a discutir ou a evitar alguém, ou protesto com a mercearia fechada |
| Bairro adormecido | 3 dos 5 em casa ou de cabeça baixa |
| Equilíbrio raro | Bairro bem, sem avisos e pelo menos 20 s à janela depois de os estores abrirem |
| Bairro vivo, app em perda | Bairro bem, com 1 ou 2 avisos |
| Gentrificação silenciosa | Tudo o resto, incluindo cumprir as metas sem nunca olhar para a rua |

"Bairro bem": pelo menos 3 dos 5 sem sinais negativos e a Letra Viva a resistir. A viragem automática da câmara no dia 3 não conta como olhar. Depois do último telefonema mostram-se 15 segundos da praça como a semana a deixou, sem texto, e a seguir um cartão com o título, uma frase e "Recomeçar".

---

## 4. Inteligência artificial e simulação

A feature avançada é a IA: o feed de cada vizinho, a decisão por utilidade e o contágio social, ligados de forma a que o que o jogador envia se veja no comportamento das pessoas. Todos os valores estão em `FeedTuning` e `TuningConfig` (ScriptableObjects) e são o ponto de calibração.

### 4.1 Duas camadas

```
Jogador escolhe destinatários
        |
   FeedSystem  -- tempo na app (o que a empresa vê)
        |
   Traços escondidos por pessoa  +  estado do bairro
        |
   Sinal do dia de cada vizinho  /  acontecimentos da manhã
        |
   UtilityBrain + ContagionSystem (Unity Behavior)  -- rua 3D (o que é verdade)
```

- **Camada do feed** (`FeedSystem`, `FeedViewer`, `FeedDay`, `FeedCareer`): engagement, cansaço, efeitos escondidos, sinais.
- **Camada da rua** (`UtilityBrain`, `ContagionSystem`, `NeighbourRoutine`): decisões, deslocações e contágio dos 14 vizinhos, em modo livre (sempre a decidir e a andar, sem turnos).

### 4.2 Perfis e traços escondidos

Cada vizinho em destaque tem **interesses públicos** (na cortiça) e **traços escondidos** de personalidade: agressividade de base, abertura a ideias diferentes e necessidade social. Ao longo da semana acumula cinco valores entre 0 e 1 que nunca são mostrados:

| Valor | Sobe com | Desce com |
|---|---|---|
| Agressividade | Posts inflamados (menos em quem é aberto) | Posts calmos |
| Bolha | Posts inflamados; posts que só confirmam os gostos | Posts-ponte |
| Isolamento | Memes e desporto | Posts-ponte |
| Apatia | Memes e desporto | Posts-ponte |
| Stress | Ser mencionado num post | |

### 4.3 Engagement

Minutos que um post rende a uma pessoa:

```
minutos = 1
        x 2,5  se combina com os interesses
        x 2,2  se é inflamado
        x (1 + min(0,15 x vezes que já viu o tema, 0,6))
        x (1 +/- 0,1 de ruído)
```

A reação visível segue os minutos: 4 ou mais, coração; 2 ou mais, para e vê; menos, passa à frente. Deitar um post fora custa 1 minuto. Memes e desporto calmos prendem a pessoa 9 vídeos e rendem 2,2 vezes mais no tempo de retenção, o que torna o "bairro adormecido" uma estratégia tentadora.

### 4.4 Do traço ao sinal

`FeedSystem.Signal` escolhe o sinal do dia de cada vizinho por ordem de prioridade: agressividade de 0,65 ou mais dá "discute"; isolamento de 0,4 dá "fica em casa"; apatia de 0,22 dá "cabeça baixa"; bolha de 0,45 dá "evita"; bolha até 0,25 numa pessoa sociável dá "visita e sorri"; o resto vai ao café. O sinal entra na decisão por utilidade como um bónus para o sítio certo (`signal*` em `TuningConfig`), e `StreetSignals` trata os encontros e afastamentos.

### 4.5 Estado do bairro

Três valores escondidos do bairro inteiro: **medo**, **desconfiança da Junta** e **apoio à livraria**. Cada post diz o que faz a cada um (campos `fear`, `distrust`, `support` em `feed_posts.json`, ver secção 6.1). `StreetState` calcula a rua de cada manhã: medo de 0,5 fecha a mercearia; desconfiança de 0,5 traz o protesto; o apoio à livraria começa em 0,55, perde 0,07 por dia e decide no dia 5 se a Letra Viva resiste (0,4 ou mais) ou fecha. As barras do monitor (Café, Mercearia, Livraria, tensão) mostram este estado real.

### 4.6 Estados internos dos vizinhos na rua

Cada vizinho da rua tem os estados da simulação herdada do protótipo, entre 0 e 1: stress, pertença, desconfiança, apatia, vontade de consumir, afinidade com a livraria e propensão ao telemóvel. Cada um tem também uma personalidade (ansioso, cético, viciado, solidário, consumista, leitor) que altera as contas. Os números iniciais e de repouso mantêm-se do GDD v1 (verificados no `TuningConfig`).

No modo livre (sem turnos nem noite) a pertença volta a um valor de repouso e cada ação escolhida há pouco perde utilidade (`freeHabit*`, `freeRestPert`), para que todos não acabem no café.

### 4.7 Decisão por utilidade

Quando o tempo num sítio acaba, o vizinho dá uma pontuação a cada ação possível (casa, café, mercearia, livraria, Junta, praça, ecrã), subtrai 0,18 à ação atual, soma um pouco de ruído aleatório e escolhe a maior (`UtilityBrain`). Exemplos:

```
casa  = 0,22 + 0,9 x stress + noite + (ansioso ? 0,3 x stress : 0)
cafe  = 0,20 + 0,7 x pertença + 0,3 x (1 - stress) - 0,35 x apatia
junta = -0,45 + 1,35 x desconfiança + 0,35 x stress - 0,3 x apatia
praca = 0,12 + 0,45 x (1 - stress) + 0,25 x pertença - 0,6 x noite
ecra  = -0,12 + 1,15 x apatia + (viciado ? 0,15 : 0)
```

Mais o bónus do sinal do dia para o sítio que lhe corresponde. A fórmula completa está em `docs/PrototypeSpec.md`.

### 4.8 Contágio social

Dois vizinhos no mesmo sítio, perto um do outro, fora de casa e fora do telemóvel aproximam o stress, a desconfiança e a pertença a 3,5% da diferença por segundo. O medo ou a calma espalham-se pelo bairro sem passar pela app. É o que faz do bairro um sistema e não uma soma de pessoas. Um vizinho ao telemóvel não é contagiado: o feed isola literalmente.

### 4.9 Orquestração com Unity Behavior

O ciclo de cada vizinho é um behavior graph do pacote Unity Behavior (1.0.16), igual para todos e gerado por código:

```
On Start (repeat) > Try In Order
   [Is Walking?  > Follow Route]
   [Got a Post?  > React to Post]
   [Wait Over?   > Choose Next Place]   (pede a decisão ao UtilityBrain)
   [Wait at Place]
```

Os nós são uma camada fina: só chamam `NeighbourRoutine`, em C# puro. As contas e os sorteios ficam na simulação, que tem de correr sem Unity (testes, calibração) e ser determinista. O `NeighbourBehaviorDriver` corre os graphs à mão, por ordem de índice, logo a seguir ao tick da simulação, para os sorteios acontecerem sempre pela mesma ordem. Antes e depois desta refatoração, 12 corridas sem ecrã e 3000 passos com a mesma semente deram o mesmo SHA1 de todos os resultados e posições.

### 4.10 Navegação

A simulação é dona da posição lógica de cada vizinho num mapa 2D de 1000 x 640 e da rota (portas, passeio, passadeiras com semáforo de peões). O corpo 3D (`NeighbourAgent`) segue essa posição com um `NavMeshAgent`, com velocidade de alcance e `Warp` se ficar longe. Assim o contágio e a calibração não dependem da cena.

### 4.11 Como se demonstra a IA

A cena `AiSandbox.unity` (fora do jogo, porque mostra estados internos) tem um painel de demonstração em UI Toolkit: ramo do graph em curso, barras dos estados escondidos, utilidade de cada ação em tempo real, últimas decisões, e no mundo a rota lógica (amarelo), o caminho do NavMesh (ciano) e os pares em contágio (magenta). O debugger do Unity Behavior mostra o graph do vizinho escolhido. Guião de 3 minutos em `docs/AI.md`, secção 8b.

---

## 5. Visualização de dados

A IA chega ao jogador através de visualizações que mostram comportamento e nunca estados de uma pessoa.

| Visualização | O que mostra | Onde |
|---|---|---|
| Central de Feeds | Um telemóvel em foco (vídeo, texto, likes, comentários a ser escritos) e cartões dos outros vizinhos que pulsam quando gostam, comentam ou pousam o telemóvel | Monitor antigo, desde o dia 1 |
| Barra da meta | Tempo na app do dia face à meta, sem números | Monitor |
| Luzes do "Quem é quem" | Quem está ao telemóvel agora | Tabuleiro |
| Estabilidade dos negócios e tensão | Café, Mercearia, Livraria e tensão da rua: o estado real do bairro nessa manhã | Monitor, depois dos estores |
| Cortiça | Perfil de cada vizinho: gostos; depois dos estores, do que tem medo e o que o irrita | Parede |
| Rua | Os 6 sinais e os acontecimentos | Janela, a partir do dia 3 |
| Jornal do bairro | O que aconteceu, nunca porquê | Fim de cada dia |
| Vista final | A praça como a semana a deixou | Final |
| Painel de demonstração | Estados escondidos, utilidade, decisões, rotas e contágio | Só na `AiSandbox` |

As barras do bairro são sobre lugares e sobre a rua, nunca sobre uma pessoa. O relatório final com gráfico do GDD v1 foi substituído pela vista final da praça, coerente com o pilar "o que se vê na rua é a verdade".

---

## 6. Conteúdo

### 6.1 Posts

45 posts do jogador, mais posts de fundo, cada um com vídeo 2D em loop (11 clips) e texto por cima. Lista completa em `docs/GDD_Posts.md`; dados em `docs/data/feed_posts.json`.

- **Tema:** meme, receita, desporto, notícia, política, polémica, boato, anúncio, livros, comunidade, opinião, pessoal.
- **Temperatura:** calma ou inflamada.
- **Pessoa mencionada** (opcional): um vizinho citado ou atacado, que fica stressado.
- **Papel:** base (ensina a regra), armadilha (inflamado, rende muito, faz mal), ruído (contraste), ponte (rende pouco mas junta bolhas), pista (alguém mostra sem querer o efeito do feed, como "Passei 6 horas a ver vídeos").
- **Autores:** vizinhos com nome para quase tudo; "Anónimo" só para armadilhas inflamadas (o jogador aprende que é mau sinal); instituições (Junta, Rádio Aurora, PSP, Fundo Atlântico, MegaShop) para notícias e anúncios.

Contagem dos 45 posts do jogador (dados atuais): 8 base, 17 armadilhas, 7 pontes, 3 pistas, 10 ruído. Há ainda 8 posts de fundo que só aparecem nos feeds.

**Efeitos no bairro:**

| Efeito | Sobe com | Desce com |
|---|---|---|
| Medo | assaltos e "vizinho novo" (8, 20, 43, 45) | desmentido da PSP (44) |
| Desconfiança da Junta | terreno, políticos, sondagem (7, 9, 19, 21, 22, 26, 41) | esclarecimento da Junta (23) |
| Apoio à Letra Viva | clube de leitura, troca de livros, abaixo-assinado (13, 14, 17, 39, 40, 42) | boato do fecho, MegaShop (16, 33) |

**Posts por dia:** 5 por dia. 2 ou 3 são fixos pela história e saem sempre, por ordem; os restantes são sorteados (com semente) sem repetir na semana.

### 6.2 Vizinhos

| Entra | Vizinho | Gostos (público) | Medo | Irrita-o | Papel |
|---|---|---|---|---|---|
| Dia 1 | Dona Rosa | receitas, comunidade, anúncios | Ficar sozinha | Quem fala mal dos vizinhos | O lado humano do bairro; cai quando a isolam |
| Dia 1 | Sr. Armando | política, notícias, polémica | Que decidam o bairro sem o ouvir | Negócios escondidos da Junta | Facilmente radicalizável |
| Dia 1 | Tiago | memes, desporto, anúncios | Ficar de fora | Sermões sobre o telemóvel | Quem mais engagement dá e mais se perde |
| Dia 2 | Leonor | livros, opinião, comunidade | Que o bairro deixe de conversar | Opiniões aos gritos | A bolha mais subtil; frequenta a livraria |
| Dia 4 | Hugo | anúncios, polémica, desporto | Que a loja feche | Quem afasta os clientes da rua | O elo entre bolhas |

Na rua cada um tem um disco da sua cor a partir do dia em que entra. Os outros 9 vizinhos da simulação são figurantes sem nome: dão vida à rua mas o jogador nunca os decide.

### 6.3 Locais

Café Aurora, Mercearia Central, Junta de Freguesia, Livraria Letra Viva, Praça (com fonte), casas da esquina e prédio do fundo. A rua tem duas passadeiras com semáforos; os vizinhos só atravessam nelas. Só se veem a partir do dia 3.

### 6.4 Estrutura da semana

| Dia | Vizinhos | Novidade | Posts fixos | Manchete | Estado do jogador |
|---|---|---|---|---|---|
| 1 | Rosa, Armando, Tiago | Tutorial, telefone, meta; estores fechados | gato perdido, reunião da Junta | Gato preto desaparecido na Rua das Flores | Inocente |
| 2 | + Leonor | Aparecem os inflamados, que rendem mais | boato do terreno, livraria sem clientes, esclarecimento da Junta | Moradores querem explicações sobre o terreno | Satisfeito |
| 3 | os mesmos 4 | **Os estores abrem**: a rua, medos na cortiça, barras do bairro | boato do fecho da livraria, presidente com promotores, #SalvarALetraViva | Letra Viva: fecho ou boato? | Revelação |
| 4 | + Hugo | Valente aperta; PSP na rua | alerta de gangue, patrulha de bairro, desmentido da PSP | PSP: zero ocorrências esta semana | Investigador |
| 5 | os 5 | Último dia; cartaz do fundo | anúncio do fundo, boato do fundo, abaixo-assinado | (vai direto ao final) | Responsável |

"Misturar" (dar a uma pessoa um post de quem pensa diferente) é o mesmo gesto de escolher quem recebe; os posts-ponte baixam a bolha e o isolamento de quem os vê.

---

## 7. Interface e controlos

### 7.1 A secretária

| Objeto | Função |
|---|---|
| Telefone fixo | Chefe e colega. Toca e atende-se com um clique. |
| Monitor antigo (Central de Feeds) | Feeds, reações, meta, velocidade; depois dos estores, negócios e tensão. |
| Tablet | O post pendente mais antigo (os outros esperam em fila). |
| Tabuleiro "Quem é quem" | Um quadrado por vizinho, luz de quem está ao telemóvel, botão TODOS, alavanca ENVIAR. |
| Quadro de cortiça | Perfis dos vizinhos. |
| Janela com estores | Fechada nos dias 1 e 2. A partir do dia 3, vista da rua e vista próxima da praça. |
| Calendário e relógio digital | Dia e hora. Decorativos. |

Saíram do v1: impressora, carimbos, mesa de mistura, CRT com mapa, tubo e caderno.

### 7.2 Controlos

Só rato: clicar para aproximar uma ferramenta, levantar ou baixar quadrados, TODOS, alavanca, atender o telefone, escolher o cartão em foco. Esc, ou um clique fora de todas as ferramentas, volta à secretária (na rua só Esc). Esc à secretária abre a pausa.

### 7.3 Vistas e UI

- Câmara fixa à secretária, que se aproxima de cada ferramenta (Cinemachine). No início do dia e no telefonema do dia 3 vai sozinha onde é preciso.
- Monitor, tablet e cortiça são painéis UI Toolkit desenhados em RenderTexture. O rato é mapeado à mão para esses painéis.
- Cartão do dia, falas com retrato e expressão, cartão da meta e jornal ficam numa camada por cima do ecrã (`DayOverlay`).
- Menu principal ("Novo Jogo", "Sair") e pausa ("Continuar", "Voltar ao Menu") em uGUI de ecrã inteiro. Não há gravação de partidas.

### 7.4 Tutorial

O playtest de 05/12 mostrou que um jogador novo se perdia a maior parte do tempo. A colega Sara passa a guiar, uma frase curta de cada vez, com um círculo sobre a ferramenta; cada passo só avança com a própria ação. O relógio do dia fica parado e há sempre "Saltar tutorial".

- **Dia 1:** o primeiro telefonema é a Sara a testar. Telefone, tablet, quadrados, luzes, TODOS, alavanca (com um post de treino que não conta nem afeta ninguém), voltar à secretária, monitor (uma moldura marca o cartão a clicar e depois a barra da meta), cortiça e despedida. Só depois liga o Dr. Valente.
- **A partir do dia 3:** sem anúncio. A primeira vez que o jogador vai à janela, à cortiça ou ao monitor, a Sara explica o que há de novo ali.
- A Sara explica as ferramentas, nunca o que os posts fazem às pessoas.

---

## 8. História e personagens

O jogador começa a trabalhar numa empresa de tecnologia do Porto, numa cave sem vista, a controlar o algoritmo de um bairro "pacato". Ao longo de cinco dias o bairro atravessa uma história que o feed pode acalmar ou incendiar: um gato perdido, o terreno da praça que a Junta talvez tenha vendido, a livraria Letra Viva com poucos clientes, uma vaga de assaltos que nunca existiu e, no último dia, um fundo imobiliário que quer a praça, contra um abaixo-assinado. O jornal de cada manhã conta o que aconteceu e nunca porquê.

- **Jogador:** sem rosto, sem nome.
- **Sara:** colega da secretária ao lado, guia do dia 1. Simpática e humana, mas ambígua: ajuda, e também tem medo de perder o emprego ("Ouvi dizer que as polémicas rendem. Não fui eu que disse." / "Agora podes ver a rua. Eu não olharia demasiado.").
- **Dr. Valente:** o chefe, só voz ao telefone e retrato. Fala de números, nunca de pessoas. Gestor moderno de sorriso fácil, não caricatura. Expressões: neutro, satisfeito, irritado, nervoso, furioso. A fala da manhã muda se o dia anterior correu bem ou mal.
- **Vizinhos:** Dona Rosa, Sr. Armando, Tiago, Leonor e Hugo (secção 6.2), e as vozes do bairro que assinam posts: Teresa, Fábio, Zé Manel, Dona Olga.

**Tom:** humor seco, frases curtas. Empresa simpática e vazia, nunca opressiva. O humor nasce da ironia, nunca do insulto.

---

## 9. Arte e ambiente

- **Contraste central:** sala quente e analógica (madeira, luz baixa de candeeiro, monitor antigo, telefone fixo, cortiça) contra uma app limpa e fria no ecrã. Esse contraste conta a história.
- **Rua:** low-poly estilizado, cores quentes, com sol e céu. A praça enche-se de luzes quando o bairro está bem.
- **UI:** paleta teal escuro (#0A2E36, painéis #0F3D47), creme (#F7E6C8, papel #F1ECE0), castanho (#2B1712) e laranja (#E04A2B), âmbar na barra da meta. Tipografia: Rubik Mono One (títulos), Familjen Grotesk (texto), JetBrains Mono (etiquetas), Newsreader (jornal). Arte da UI, retratos e logo do Guilherme Melo.
- **Posts:** 11 vídeos 2D animados em loop e o texto de cada post em imagem, gerados pelo grupo.
- **Personagens na rua:** disco de cor sob cada utilizador da app; poses para cada sinal (telemóvel aceso na mão, braços à frente, aceno).

### 9.1 Origem dos assets

- Kenney (kenney.nl): edifícios, estrada, veículos, personagens, relva e árvores.
- KayKit (Kay Lousberg), Furniture Bits: mobília e objetos da sala.
- pmndrs market (poimandres): modelos soltos.
- Objetos da secretária (monitor, tablet, tabuleiro, alavanca, telefone): primitivas e materiais.
- Texturas procedurais geradas em código; fontes OFL (Google Fonts).
- Registo completo e licenças em `CREDITS.md`.

---

## 10. Áudio

Todo o som é diegético e quase todo sintetizado em código (`ProceduralAudio`, `StreetSounds`), sem material de terceiros além de duas gravações de licença livre.

- **Secretária:** campainha de um toque quando chega um post, botão TODOS, alavanca, quadrados, estores, toque do telefone.
- **Ambiente:** trânsito ao longe, abafado (filtro passa-baixo) dentro do escritório e nítido só na vista da rua com os estores abertos.
- **Sinais:** porta e chave (fica em casa), vozes a discutir, "hmpf" e passos (evita), olá e riso (visita), colher na chávena (café, gravação). "Cabeça baixa" é silenciosa de propósito.
- **Acontecimentos:** estore metálico (mercearia), corrente e cadeado (livraria fecha), sineta e palmas (livraria resiste), cântico (protesto), sirene (PSP), papel ao vento (cartaz), pássaros (praça cheia, gravação). No escritório ouvem-se baixos e abafados.
- Nada da rua soa antes de os estores abrirem; a vista final fica em silêncio de sinais. Volumes em `AudioMix`. Um ficheiro em `Audio/Resources/Sounds` com o nome de um som substitui o sintetizado.
- O vídeo promocional tem música sintetizada pelo grupo.

---

## 11. Especificação técnica

- **Motor:** Unity 6000.6.1f1, Universal Render Pipeline, Input System.
- **Pacotes:** Unity Behavior 1.0.16, Cinemachine, glTFast, AI Navigation, Newtonsoft Json, TextMeshPro.
- **Linguagem:** C#, namespace `EchoChamber`, uma classe por ficheiro. Git.
- **Plataforma:** PC; build em macOS.

### 11.1 Arquitetura

| Assembly | Conteúdo |
|---|---|
| `EchoChamber.Simulation` | C# puro, sem referências ao motor. Feed (`FeedSystem`, `FeedViewer`, `FeedDay`, `FeedCareer`, `Endings`), rua (`UtilityBrain`, `ContagionSystem`, `NeighbourRoutine`, `WorldRouter`), `SimRandom`, valores. |
| `EchoChamber.Game` | Cena, secretária (`RoomInput`, `FeedGameController`), UI, rua (`StreetState`, `StreetSignals`, `NeighbourAgent`), nós do Unity Behavior e `NeighbourBehaviorDriver`, áudio. |
| `EchoChamber.Editor` | Construtores da cena (`GameSceneBuilder`, `RoomV2Builder`, `StreetBuilder`), do behavior graph e importadores de conteúdo. |
| `EchoChamber.Tests` | Testes EditMode. |

A cena `Game.unity` (sala e rua juntas) é reconstruída pelo menu `Echo Chamber/Build Game Scene (v2)`; alterações manuais perdem-se, por isso tudo passa pelos construtores.

### 11.2 Dados e determinismo

- Conteúdo em `docs/data/feed_*.json` (posts, perfis, comentários, diálogos, história por dia, finais, tutorial), importado pelo menu `Import Feed Content (v2)` para ScriptableObjects. Vídeos em `Art/Videos`, textos dos posts em `Art/Overlays`.
- Números do jogo em `FeedTuning` (feed, metas, rua, finais) e `TuningConfig` (simulação dos vizinhos).
- Toda a aleatoriedade passa por `SimRandom` com semente injetável; no Play Mode os graphs correm por ordem fixa.

### 11.3 Testes e qualidade

- 139 testes EditMode a passar (feed, dias, finais, posts fixos em 20 sementes, rotina dos vizinhos, equivalência dos graphs).
- Simulação de partidas sem ecrã com jogadores automáticos por estratégia (60 partidas cada) para verificar que os finais são alcançáveis e que nenhuma estratégia cega ganha:

| Estratégia | Resultado mais frequente |
|---|---|
| Seguir a sugestão da app | 0 avisos; Bairro trancado 29, Gentrificação 20, Equilíbrio 11 |
| Só conteúdo calmo | Bairro vivo 38, Equilíbrio 11, Despedido 7, Adormecido 4 |
| Misturar com cuidado | Equilíbrio raro 52, Bairro vivo 8 |
| Só memes | Despedido 34, Adormecido 23 |

- Menu de desenvolvimento (F1, só em builds de desenvolvimento): saltar dias, montar sinais e acontecimentos, ver finais.

---

## 12. Produção

### 12.1 Calendário

| Marco | Conteúdo | Estado |
|---|---|---|
| M0 a M4 | Projeto, simulação, mundo, sala, turno v1 | Feito |
| 2.2 (11/11) | GDD v1 e primeiro protótipo (design v1) | Entregue |
| Fase 0 (08/11) | Pivot e GDD v2 | Feito |
| Fase 1 | Núcleo: dia 1 com 3 vizinhos e Central de Feeds | Feito |
| IA (27/11) | Unity Behavior, cena e painel de demonstração | Feito |
| UI (30/11) | Integração da UI e arte do Guilherme | Feito |
| Fase 2 (03 a 05/12) | Secretária nova, rua, sinais, acontecimentos, finais, tutorial | Feito |
| Fase 3 (05 a 07/12) | Som, vídeos de entrega, documentação final | Feito, polimento em curso |
| D3.1 | GDD v3 e protótipo final | Esta entrega |

### 12.2 Divisão de tarefas

| Área | Responsável |
|---|---|
| Design v2, simulação, IA e Unity Behavior | Miguel |
| Secretária, rua, finais, tutorial, som e integração | Miguel |
| UI, retratos, fontes, logo e arte de interface | Guilherme |
| Vizinhos e personagens | Guilherme |
| Documentação (scope document, GDD) e vídeos | Ambos |

### 12.3 Riscos e mitigação

| Risco | Mitigação |
|---|---|
| Jogador perdido nos primeiros minutos | Tutorial guiado pela Sara, uma ferramenta de cada vez (feito após playtest) |
| Feeds ilegíveis com 5 pessoas | Um telemóvel em foco e cartões que só sinalizam eventos; vizinhos por etapas |
| Sinais pouco claros a distância | Vista próxima da praça, poses e sons por sinal, nome ao passar o rato |
| Jogo resolvido de olhos fechados | Simulação por estratégia: seguir a app ou só calmo não chega ao Equilíbrio raro na maioria das partidas |
| Metas mal calibradas | Calibradas com jogador automático; recalibrar após playtest com jogadores reais |
| Cena gerada por código perde edições | Todas as alterações passam pelos construtores |

### 12.4 Limitações conhecidas e trabalho futuro

- Metas (5, 8, 8, 12, 13) calibradas só com jogadores automáticos; falta playtest dos 5 dias com alguém de fora.
- A rua só muda de manhã: o que se envia no dia 5 vê-se apenas na vista final.
- Nos finais Despedido e Gentrificação a rua fica como estava.
- O carro da PSP passa tapado pelas árvores nas pontas da rua.
- Se o jogador falhar uma meta, o jogo não lhe explica porquê (de propósito, mas pode frustrar).
- O GDD v2 previa que acumular avisos tirasse liberdade (o chefe a escolher posts); não foi feito: os avisos só levam ao despedimento.
- Sem gravação de partidas nem build Windows.

---

## 13. Um post em um minuto

Dia 3, a meio da manhã. Os estores acabaram de abrir. Toca a campainha e chega ao tablet um post anónimo: "A livraria vai fechar. Dizem que o senhorio já recebeu proposta de um fundo." O tabuleiro já tem dois quadrados levantados, a Leonor e o Sr. Armando: a app sabe que é para eles.

O jogador olha para o monitor. O cartão do Tiago está parado: pousou o telemóvel. Na cortiça, ao lado da Leonor, há uma nota nova: tem medo "que o bairro deixe de conversar". Lá fora, na praça, o Sr. Armando está de braços à frente, virado para alguém.

Baixa o quadrado do Armando. Hesita na Leonor e baixa-o também. Levanta o Tiago, que nem gosta de livros, e puxa a alavanca. No monitor, o post entra no feed do Tiago, que passa à frente em meio segundo. A barra da meta mal se mexe. O próximo post é a Leonor a perguntar se alguém quer trocar livros. Esse vai para todos.

No fim do dia o Dr. Valente liga: "Não chegámos à meta. Isto fica registado." O jornal do bairro diz que se fala de um fundo interessado no prédio. Não diz porquê. É o jogador que tem de perceber.

---

## 14. Anexos e referências

- `docs/GDD.md`: GDD v2, documento de trabalho do design v2.
- `docs/GDD_v1.pdf`: GDD v1, entregue no 2.2.
- `docs/GDD_CHANGELOG.md`: tudo o que mudou face ao GDD v1, com datas e estado.
- `docs/GDD_Posts.md`: os 45 posts com tema, temperatura, papel e efeitos.
- `docs/AI.md`: a IA dos vizinhos em detalhe e o guião de demonstração.
- `docs/DECISIONS.md`: decisões de design e implementação, com data e motivo.
- `docs/PrototypeSpec.md`: regras e números exatos da simulação dos vizinhos.
- `docs/ScopeDocument.md`: scope document entregue (D1, design v1).
- `docs/data/feed_*.json`: conteúdo do jogo.
- `docs/screenshots/`: capturas do jogo e da demonstração da IA.
- `CREDITS.md`: origem e licenças dos assets.
