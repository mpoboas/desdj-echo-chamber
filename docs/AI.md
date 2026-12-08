# IA dos vizinhos (Echo Chamber)

Este documento explica como está feita a inteligência artificial dos vizinhos. É a feature avançada da cadeira DESDJ: decisão por utilidade e contágio social, mostradas ao jogador como comportamento visível. As regras de jogo do design v1 (carimbos, talões) já não existem, mas as regras da simulação mantêm-se (ver `docs/PrototypeSpec.md`).

## 1. Resumo

- Cada vizinho tem valores escondidos (stress, pertença, etc.) que mudam com o tempo, com o sítio onde está e com os posts que recebe.
- De vez em quando, cada vizinho escolhe o que fazer a seguir (ir a casa, ao café, à praça, ao ecrã...). A escolha é por **utilidade**: cada ação recebe uma pontuação e ganha a mais alta (`UtilityBrain`).
- Vizinhos que estão juntos no mesmo sítio influenciam-se uns aos outros: é o **contágio social** (`ContagionSystem`).
- O ciclo "caminhar, esperar, reagir a um post, decidir" é orquestrado por um grafo do **Unity Behavior** (`NeighbourBehavior`), mas todas as contas e sorteios vivem em C# puro (`NeighbourRoutine`).
- O corpo 3D (`NeighbourAgent`) só segue a simulação com um `NavMeshAgent`. A simulação manda; o Unity mostra.

## 2. As camadas

```
Simulation (C# puro, sem Unity)          Apresentação (Unity)
-----------------------------------      ------------------------------------
UtilityBrain      decide                 NeighbourBehaviorDriver  corre os grafos
ContagionSystem   contágio               Nós do Behavior (camada fina)
NeighbourRoutine  ciclo do vizinho       NeighbourAgent  NavMeshAgent + animação
WorldRouter       rotas e passadeiras    WorldMap        coordenadas lógicas -> 3D
SimRandom         sorteios com semente
TuningData        todos os números
```

A pasta `Simulation` é um assembly sem referências ao motor (`noEngineReferences`, ver `docs/DECISIONS.md`, 2026-11-03). Isto traz três vantagens:

- **Testes:** os testes EditMode correm a simulação sem cena.
- **Relatório de balanço:** corridas "headless" (sem ecrã) com várias políticas e sementes.
- **Determinismo:** toda a aleatoriedade passa por `SimRandom`, que recebe uma semente (`new SimRandom(seed)`). Com a mesma semente, o resultado é igual.

## 3. Estado de cada vizinho

Está na classe `Neighbour`. Os valores escondidos, todos entre 0 e 1:

| Campo | Significado em palavras simples |
|---|---|
| `Stress` | Quão nervoso está. Sobe com medo e polícia, desce em casa, no café e na praça. |
| `Pert` | Pertença: quão ligado se sente à comunidade. |
| `Compra` | Vontade de ir às compras. Sobe com o tempo e desce depois de ir à mercearia. |
| `Desc` | Desconfiança: quanto desconfia dos outros. |
| `Apat` | Apatia: quão desligado e passivo está. |
| `LivAff` | Afinidade com a livraria (os leitores têm mais). |
| `Phone` | Probabilidade base de ver os posts que recebe (os viciados têm mais). |

Os valores iniciais vêm de intervalos em `TuningData` (por exemplo `initStress`, `initPert`). Cada vizinho tem ainda um traço (`Trait`, como ansioso ou viciado) que altera as contas.

**Estes números nunca são mostrados ao jogador.** É um pilar do jogo (`docs/GDD_v3.md`, secção 1.4): o jogador só vê comportamento, como ficar em casa, andar de cabeça baixa ou discutir na praça (`docs/GDD.md`, secção 5). `NeighbourAgent` só usa estes valores para escolher a animação e o símbolo de reação.

## 4. Decisão por utilidade (`UtilityBrain`)

As ações possíveis são `Casa`, `Cafe`, `Mercearia`, `Livraria`, `Junta`, `Praca` e `Ecra`. O método `Score` dá uma pontuação a cada uma, a partir do estado do vizinho e do contexto (`BrainContext`): é de noite? A mercearia e a livraria estão abertas? Há polícia na rua? Há festa?

O método `Choose` faz isto para cada ação:

1. Calcula a pontuação base.
2. Se for a ação atual, subtrai `currentActionPenalty` (evita repetir sempre o mesmo).
3. Soma um pouco de ruído: `rng.Value() * utilityNoise` (o sorteio vem do `SimRandom`).
4. Guarda a ação com a pontuação mais alta.

Fórmula real do café, com os campos de `TuningData`:

```
Cafe = cafeBase + Pert * cafePertW + (1 - Stress) * cafeCalm - Apat * cafeApat
```

Exemplo ilustrativo (valores inventados só para explicar, dentro dos intervalos iniciais): um vizinho com `Pert` 0.5, `Stress` 0.2 e `Apat` 0.2 dá `0.20 + 0.7*0.5 + 0.3*0.8 - 0.35*0.2 = 0.72`. A `Casa` desse vizinho dá `casaBase + Stress * casaStress = 0.22 + 0.9*0.2 = 0.40` (de dia e sem traço ansioso). O café ganha. Se o `Stress` subir muito, o termo `casaStress` pesa mais e o vizinho tende a ficar em casa. É assim que a tensão se vê no comportamento.

Os casos fechados (mercearia ou livraria encerradas) usam `utilityClosed`.

## 5. Contágio social (`ContagionSystem`)

Dois vizinhos só se influenciam se `CanInteract` for verdadeiro:

- estão no mesmo sítio (`Place`);
- nenhum está em casa (`CasasN` ou `CasasS`);
- nenhum está ao ecrã (`ActionKind.Ecra`), ou seja, nenhum está ao telemóvel;
- a distância entre eles é no máximo `contagionRadius`.

Quando podem, aproximam-se `Stress`, `Desc` e `Pert`: em cada passo, cada valor move-se uma fração da diferença (`contagionRate` vezes `dt`) na direção do outro. Um vizinho calmo ao lado de um nervoso fica um pouco mais nervoso, e o nervoso acalma um pouco.

Em cada interação, o tempo passado juntos soma-se em `Links` (um dicionário por vizinho). Este tempo é a base para descobrir quem anda com quem (parâmetros `relationRadius`, `relationTime`, `relationCap`).

## 6. O ciclo do vizinho com Unity Behavior

Cada vizinho tem um `BehaviorGraphAgent` com o mesmo grafo, gerado por código em `NeighbourGraphBuilder.cs`:

```mermaid
flowchart TD
    A["On Start (repeat)"] --> B[Try In Order]
    B --> C[Sequence]
    B --> D[Sequence]
    B --> E[Sequence]
    B --> F[Wait at Place]
    C --> C1["Is Walking?"] --> C2[Follow Route]
    D --> D1["Got a Post?"] --> D2[React to Post]
    E --> E1["Wait Over?"] --> E2["Choose Next Place"]
```

O `Try In Order` tenta os ramos da esquerda para a direita e fica com o primeiro que dá sucesso. Os ramos:

1. **Is Walking? > Follow Route:** se está a caminho, continua enquanto `IsWalking` for verdade.
2. **Got a Post? > React to Post:** se chegou um post, chama `NeighbourRoutine.ReactToPost`.
3. **Wait Over? > Choose Next Place:** se o tempo no sítio acabou, chama `NeighbourRoutine.Decide`, que usa o `UtilityBrain` e começa a rota.
4. **Wait at Place:** caso contrário, fica onde está.

As verificações ("Is Walking?", "Got a Post?", "Wait Over?") são nós de ação que devolvem sucesso ou falha, para o grafo ser simples de ler e gerar por código (`docs/DECISIONS.md`, 2026-11-27).

**Os nós são uma camada fina.** A classe base `NeighbourAction` só encontra o vizinho do objeto e chama `NeighbourRoutine`. Os nós nunca decidem nem sorteiam números.

**Como um post encurta a espera.** Em `PostDelivery`, quando o post chega a um vizinho parado, sorteia-se o novo tempo de espera (`dwellAfterPost`) e guarda-se em `Neighbour.PendingPostDwell`. O nó React to Post aplica-o: `Dwell = min(Dwell, PendingPostDwell)`. O sorteio fica no mesmo sítio de antes para a ordem dos números aleatórios não mudar.

**Modo interno e modo externo.** `NeighbourRoutine.ExternalControl` define quem dispara os passos discretos:

- `false` (testes, runner headless, balanço): o próprio `Step` reage e decide, sem Unity.
- `true` (Play Mode com grafo): o `Step` só caminha e desconta o tempo, e o grafo chama `ReactToPost` e `Decide`.

Assim os testes e o balanço continuam a correr sem o Unity Behavior.

**Ordem determinista.** O relógio contínuo (caminhar, descontar o tempo) fica na simulação porque usa o `dt` da simulação, que respeita a velocidade do jogo. O `NeighbourBehaviorDriver` desativa a atualização automática dos grafos e corre-os à mão, por ordem de índice do vizinho, logo depois do tick da simulação. Assim os sorteios acontecem sempre pela mesma ordem. Diferença conhecida: no Play Mode a decisão pode atrasar até um frame.

## 7. Movimento com NavMesh

A simulação é dona da posição **lógica** num mapa de 1000 x 640 (`worldWidth`, `worldHeight`) e da rota. O `WorldRouter` cria os pontos da rota: portas, passeio e passadeiras. Nas passadeiras o vizinho espera pelo semáforo de peões (`Traffic.PedGreen`) antes de atravessar.

O `NeighbourAgent` converte a posição lógica para 3D com `WorldMap.ToWorld` e segue-a com um `NavMeshAgent`:

- a velocidade acompanha a da simulação, com um fator de alcance (`catchUpSpeed`) e um extra proporcional à distância;
- se ficar longe demais, faz `Warp` para a posição certa;
- dentro de um edifício, o corpo fica escondido e o agente desligado.

A posição lógica manda porque o contágio, as relações e o balanço não podem depender da cena.

## 8. Como verificar

1. Menu `Echo Chamber/AI/Build Neighbour Behavior Graph`: gera `Assets/_Project/Data/AI/NeighbourBehavior.asset`. Pode abrir-se no editor de Behavior Graph para o ler.
2. Menu `Echo Chamber/AI/Build AI Sandbox Scene`: gera `Assets/_Project/Scenes/AiSandbox.unity` (rua, vizinhos com grafo, um `AiSandboxDirector` que publica os posts e avança turnos e dias).
3. Abrir `AiSandbox.unity` e carregar em Play: vêem-se os vizinhos a andar, esperar e decidir. Captura de referência: `docs/screenshots/ai_sandbox_playmode.png`.
4. Menu `Echo Chamber/Run EditMode Tests`: corre os testes da simulação.
5. **Prova de equivalência** (`docs/DECISIONS.md`, 2026-11-27): antes e depois de mover o ciclo para `NeighbourRoutine`, 12 corridas headless (3 políticas x 4 sementes) e 3000 passos de uma corrida com semente 7 deram o mesmo SHA1 de todos os resultados e posições. A refatoração não mudou o comportamento.

## 8b. Como mostrar ao professor (guião de 3 minutos)

Há três coisas visuais, todas na cena `AiSandbox.unity`. Nenhuma faz parte do jogo: servem para explicar a IA.

**1. Painel de demonstração** (`AiDebugOverlay`, aparece sozinho em Play). Captura: `docs/screenshots/ai_demo_panel.png`.

- Clicar num vizinho na rua, ou usar as setas, para o escolher. `H` esconde o painel.
- **Graph agora:** que ramo do behavior graph está a correr (Follow Route, React to Post, Choose Next Place ou Wait at Place, com os segundos que faltam).
- **Estados escondidos:** as barras de stress, pertença, desconfiança, apatia, consumo e livraria. No jogo nunca se mostram; aqui é para provar que existem e mudam.
- **Utilidade de cada ação:** a pontuação que o `UtilityBrain` dá a cada sítio, em tempo real, a verde a que ganha (sem o ruído aleatório; a ação atual já com o desconto). É a parte "personalidade": dois vizinhos no mesmo sítio têm barras diferentes porque os estados e o traço são diferentes.
- **Últimas decisões:** cada vez que um graph chama o `UtilityBrain`, aparece aqui quem foi para onde.
- Botões 1x, 2x e 4x para acelerar.

**2. Linhas no mundo** (navegação e contágio):

- **Amarelo:** a rota lógica que a simulação calculou (portas, passeio, passadeiras).
- **Ciano:** o caminho que o `NavMeshAgent` está a seguir no NavMesh para acompanhar essa rota.
- **Magenta:** dois vizinhos que estão a trocar contágio neste momento (mesmo sítio, perto, fora de casa e do telemóvel).

**3. Debugger do Unity Behavior** (de série no Unity). Captura: `docs/screenshots/ai_behavior_graph_debug.jpg`.

- Em Play, abrir `Assets/_Project/Data/AI/NeighbourBehavior.asset` (duplo clique). Clicar num vizinho no painel seleciona-o também na Hierarchy, e o editor do graph passa a mostrar esse vizinho (botão "Debug" na barra).
- Cada nó mostra o estado: a correr, sucesso ou falha.
- Nota: na verificação feita a 2026-11-27 com o Unity em segundo plano, os ícones da janela não se atualizaram (os estados reais dos nós foram confirmados por código e estão certos). Com o editor em primeiro plano, que é o caso normal numa apresentação, confirmar antes da aula. O painel mostra sempre o ramo certo na linha "Graph agora".

**Ver o NavMesh na Scene view:** com a cena em Play, na Scene view ativar o overlay "AI Navigation" e a opção para mostrar a NavMesh; ao selecionar um vizinho, o `NavMeshAgent` desenha o caminho. (Funcionalidade do pacote AI Navigation; não testada nesta sessão.)

**Guião sugerido:**

1. Play, escolher a Dona Rosa: mostrar as barras de utilidade e explicar a fórmula do café (secção 4).
2. Esperar que decida: a decisão aparece em "Últimas decisões", a linha amarela mostra a rota e a ciano o NavMesh.
3. Mostrar uma linha magenta no café e explicar o contágio (secção 5).
4. Abrir o graph com o vizinho selecionado e mostrar que é o graph que pede a decisão ao `UtilityBrain`.
5. Fechar com a pergunta "porque não está tudo no graph?" (secção 10).

## 9. Ligação à visualização de dados e ao jogo v2

Há que ser claros sobre o estado atual:

- A partir do dia 3 a rua com estes vizinhos vê-se pela janela da secretária, em `Game.unity` (os estores abrem ao dia 3).
- A IA também se vê sozinha na cena de verificação `AiSandbox.unity`, com o painel de demonstração (não faz parte do jogo).
- A visualização de dados do jogo é a Central de Feeds, as barras do bairro no monitor, a cortiça e a vista final da praça (`docs/GDD_v3.md`, capítulo 5).
- No jogo, o jogador deduz o sistema pelo comportamento (ficar em casa, discutir na praça, evitar alguém), nunca por números.

## 10. Perguntas prováveis

**Porque não pôr tudo no behavior graph?**
Porque a simulação tem de correr sem Unity, em testes e no balanço, e tem de ser determinista. O grafo só orquestra o ciclo. As contas e os sorteios ficam em C# puro.

**Como garantem que é determinista?**
Toda a aleatoriedade passa por `SimRandom` com semente. No Play Mode, o `NeighbourBehaviorDriver` corre os grafos por ordem fixa. A prova de equivalência com SHA1 confirma que o refactor não mudou os resultados.

**Onde estão os valores?**
Em `TuningData`, embrulhado no ScriptableObject `TuningConfig`. Os nós e as classes de IA não têm números fixos (pilar "Valores em dados"). Nota: o asset guarda a sua própria cópia, por isso depois de mudar os valores por defeito no código é preciso atualizar o asset (`docs/DECISIONS.md`, 2026-11-06).

**O jogador vê os valores escondidos?**
Não. Só vê comportamento e símbolos de reação.

**Porque um NavMeshAgent se a simulação já tem a posição?**
A simulação precisa de posições simples para o contágio e o balanço. O NavMesh trata do aspeto: caminhar com suavidade pelo cenário 3D.
