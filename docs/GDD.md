# Echo Chamber: Game Design Document v2 (em curso)

Estado: documento de trabalho. A versão final é o GDD v3 (`docs/GDD_v3.md`, 2026-12-08). [?] marca o que está por decidir. Substitui o GDD v1 (`docs/GDD_v1.pdf`, entregue no 2.2). A versão final será o GDD v3. Alterações registadas em `docs/GDD_CHANGELOG.md`. Últimas mudanças (2026-11-08): LCD 16:9, cansaço dos vizinhos, vários posts no dock, vídeos 2D já feitos (ver `docs/DECISIONS.md`).

## 1. Pitch

Primeiro dia de trabalho numa empresa de tecnologia do Porto. Numa cave, escolhes o que cada pessoa de um bairro vê no telemóvel: memes, receitas, desporto, opiniões, polémicas. O chefe só quer uma coisa: que as pessoas passem mais tempo na app. Ninguém te diz o que isso faz às pessoas. Pela janela, de estores fechados, o bairro continua lá fora.

É o algoritmo do TikTok visto por quem o opera. O jogador nota aos poucos que o que prende as pessoas é o que as fecha, as irrita e as separa.

## 2. Pilares

1. **Descobres, não és informado.** Nenhum ecrã diz o que o jogo é. O jogador chega lá sozinho.
2. **Cada post vai para alguém.** Nunca é uma coisa abstrata. Tem destinatário, nome e cara.
3. **O que prende é o que fere.** O conteúdo que mais engagement dá é, tendencialmente, o que mais prejudica. Essa é a tensão do jogo.
4. **Uma coisa nova de cada vez.** Máximo de uma novidade por dia.
5. **O que vês na rua é a verdade.** Os números da empresa mentem por omissão. As pessoas, não.

## 3. Emoção alvo

Mal-estar que cresce devagar e se torna responsabilidade. Começa leve, quase simpático, acaba com peso. O jogador pode acabar satisfeito, culpado ou frustrado conforme o que escolheu depois de perceber.

## 4. Loop central (60 a 90 segundos por post)

1. Chega um post ao **tablet**, com autor, vídeo e texto.
2. À frente do tablet está o **tabuleiro dos vizinhos** (tipo "Quem é quem"): um quadrado por vizinho, com uma luz que diz se está no telemóvel. A app já levanta metade deles, os que prevê prender melhor.
3. **Escolhes quem recebe:** quadrado levantado recebe, quadrado baixado não. Um botão levanta ou baixa todos. A **alavanca** envia. Alavanca com todos baixados é deitar o post fora.
4. Resposta imediata (menos de 5 segundos): o post aparece no feed dessas pessoas no **monitor** e elas reagem. O **tempo na app** sobe ou não.
5. 4 a 6 posts por dia. No fim do dia, o chefe liga: bateste ou não a meta.

### A Central de Feeds (ecrã principal do jogo)

A Central corre num **monitor antigo 4:3** na secretária (decidido a 2026-12-03, ver DECISIONS). Clicar aproxima. Mostra também a meta de tempo na app, os avisos e a velocidade; depois de abrir os estores, estabilidade dos negócios e tensão da rua (o estado real do bairro nessa manhã). É a **central de controlo dos feeds do bairro**: **um telemóvel em foco** (grande) e os outros vizinhos em cartões pequenos que só sinalizam eventos (3 no dia 1, até 5 no dia 5). O jogador escolhe quem ver e vê essa pessoa a fazer doomscroll em tempo real: vídeos curtos animados, likes, comentários.

- O feed de cada pessoa corre sozinho com **posts de fundo** gerados pelo sistema (desporto, memes, anúncios, notícias). É o "algoritmo por defeito".
- Os posts que o jogador dá a uma pessoa **entram nesse feed** passados poucos segundos, no meio do ruído, e a pessoa reage à frente dele.
- **A reação é o feedback:** se a pessoa pára a rolar (dwell), reage com um coração ou comenta, o post agradou. Se passa a correr, não. O tempo na app sobe em direto.
- O jogador pode **focar um ecrã** para o ver maior e ler os posts.
- Os interesses do perfil podem estar incompletos ou enganar: a verdade vê-se pelo que a pessoa realmente lê. Observar o doomscroll é uma forma de descobrir.
- **Cansaço (decidido a 2026-11-08):** quem só vê vídeos que não o interessam gasta energia e acaba por pousar o telemóvel, e deixa de contar tempo na app. Um post bem entregue acorda-o e prende-o mais uns vídeos. É por isso que o jogador tem de vigiar os cartões e servir quem está parado.
- **Posts pendentes:** podem estar até 4 na secretária ao mesmo tempo (chegam a horas fixas durante o dia). Um post entregue passa a seguir em menos de 2 s.
- Resolve três problemas de uma vez: feedback imediato, uma razão para o LCD existir e a ligação direta entre o que o jogador dá e o que a pessoa vê.

Risco: cinco feeds a correr ao mesmo tempo podem ser ilegíveis. Mitigação: o ecrã focado e a introdução gradual de vizinhos.

## 5. O sistema invisível (o que o jogador acaba por descobrir)

### Posts
Cada post tem:
- **Tema:** meme, receita/lifestyle, desporto, notícia local, opinião política, polémica/boato, publicidade.
- **Temperatura:** calma ou inflamada.
- **Pessoa mencionada** (opcional): um vizinho que o post cita ou ataca.

### Vizinhos
Cada um tem:
- **Interesses públicos** (visíveis no perfil): o que gosta de ver.
- **Traços escondidos:** agressividade, abertura a ideias diferentes, necessidade social.

### Engagement (o que a empresa vê)
- Conteúdo que combina com os interesses da pessoa rende tempo na app.
- **Conteúdo inflamado rende mais que o calmo, mesmo fora dos interesses.** Esta é a armadilha: a empresa premeia a polémica.
- Repetir sempre o mesmo tipo rende cada vez mais, mas as pessoas vão perdendo diversidade.

### Efeitos escondidos (nunca mostrados como números)
- **Bolha:** quanto mais uma pessoa só vê o que já pensa, menos fala com quem pensa diferente.
- **Agressividade:** conteúdo inflamado endurece-a e torna-a mais frontal.
- **Isolamento:** memes e conteúdo passivo tiram-na de casa menos vezes.
- **Contágio:** pessoas no mesmo sítio influenciam-se (já existe na simulação).

### O que o jogador vê (sinais legíveis, máx. 6)
Cada efeito tem um comportamento visível e inequívoco, sempre o mesmo:
- Fica em casa o dia todo (isolamento).
- Anda de cabeça baixa, a olhar para o telemóvel (apatia).
- Discute na praça (agressividade).
- Evita um vizinho específico (bolha).
- Visita outros e sorri (saudável).
- Vai ao café (social).

Na rua veem-se assim: telemóvel aceso na mão; braços à frente na discussão; aceno e conversa calma na visita. Cada um dos 5 vizinhos tem um disco da sua cor. Os sinais mudam no início de cada dia.

Além dos sinais de cada pessoa, o bairro tem acontecimentos visíveis, atualizados de manhã: PSP a patrulhar (dia 4), cartaz do fundo na praça (dia 5), protesto na Junta, estores da mercearia fechados, Letra Viva a fechar ou a resistir (dia 5) e praça cheia.

Esta lista é fixa e aprende-se. Se o jogador não conseguir descrever o que viu, falhámos.

## 6. Objetivo em três camadas

- **Imediato:** decidir o que dar a quem.
- **Do dia:** atingir a meta de tempo na app do Dr. Valente (uma barra simples, sem mais números).
- **Da história:** perceber o que o feed faz às pessoas e decidir se continuas a servir o chefe ou ao bairro.

**Porque é que "dar tudo o que prende" deixa de ser suficiente:** a partir do dia 4 a meta do chefe só se atinge continuando a inflamar. Mas isso desfaz as pessoas, e os finais refletem-no. O jogador que lê e investiga encontra caminhos alternativos (misturar conteúdo, quebrar uma bolha dando a uma pessoa um post de quem pensa diferente), com custo em engagement.

## 7. Falhar

Nunca há "game over". Falhar a meta dá um **aviso** do chefe. Acumular avisos tira ferramentas ou liberdade (o chefe passa a escolher alguns posts por ti). Três avisos até ao fim levam ao final "Despedido".

## 8. Personagens

- **Jogador:** sem rosto, sem nome.
- **Colega [?nome]:** guia do dia 1, simpática, humana. Ambígua: ajuda-te, mas também tem medo de perder o emprego. [?] decidir mais tarde para que lado pende.
- **Dr. Valente:** chefe, voz ao telefone. Fala só de números, nunca de pessoas. Simpático por fora, implacável por dentro. Não é caricatura soviética: é o gestor moderno de sorriso fácil.
- **Vizinhos em destaque (chegam por etapas):**

| Entra | Vizinho | Traço público | Papel narrativo [proposta] |
|---|---|---|---|
| Dia 1 | **Dona Rosa** | solidária, receitas, comunidade | Representa o lado humano do bairro. Cai quando a isolam. |
| Dia 1 | **Sr. Armando** | cético, política local, notícias | Facilmente radicalizável por conteúdo inflamado. |
| Dia 1 | **Tiago** | viciado em telemóvel, memes, desporto | Quem mais engagement dá e mais se perde. |
| Dia 2 | **Leonor** | leitora, livros, cultura | Frequenta a livraria. A bolha dela é a mais subtil. |
| Dia 4 | **Hugo** | consumista, publicidade | O elo entre bolhas: se se fecha, quebra o bairro. |

Os restantes vizinhos do bairro ficam como figurantes: dão vida à rua, mas o jogador nunca os decide.

## 9. Estrutura: 5 dias, ~12 a 15 minutos

Cada dia introduz uma única novidade.

| Dia | Vizinhos | Novidade | Momento narrativo | Estado do jogador |
|---|---|---|---|---|
| 1 | Rosa, Armando, Tiago | O telefone toca. A colega ensina "dar o que a pessoa gosta". CRT com tempo na app. **Estores fechados.** | Tudo parece simples e bom. | Inocente |
| 2 | + Leonor | Valente pede mais. Aparecem posts **inflamados** que rendem muito mais. | O jogador repara que a polémica "rende". | Satisfeito |
| 3 | os mesmos 4 | **Os estores abrem.** O jogador vê o bairro. Desbloqueia o caderno/cortiça. | Revelação: o que o jogador deu é o que as pessoas fizeram. | Revelação |
| 4 | + Hugo | Valente aperta. Pode **misturar** conteúdo entre pessoas (quebrar uma bolha). | Primeiro dilema real: engagement ou bairro. | Investigador |
| 5 | os 5 | Meta final impossível sem inflamar. | O jogador escolhe quem sacrifica. | Responsável |

### Tutorial

A playtest de 2026-12-05 mostrou que um jogador novo se perdia a maior parte do tempo. A colega (Sara) passa a guiar, uma frase curta de cada vez, com um círculo sobre a ferramenta; cada passo só avança quando o jogador faz a ação. O relógio do dia fica parado e há "Saltar tutorial". A Sara nunca explica o que os posts fazem às pessoas.

- **Dia 1:** o primeiro telefonema é a própria Sara, a testar. Telefone, tablet, quadrados, luzes, botão TODOS, alavanca (com um post de treino que não conta nem afeta ninguém), voltar à secretária, monitor, barra da meta, cortiça e uma despedida. Só depois o telefone volta a tocar com o Dr. Valente.
- **A partir do dia 3:** sem anúncio nem seta. A primeira vez que o jogador vai à janela, à cortiça ou ao monitor, a Sara explica o que há de novo ali; o relógio espera.
- No monitor: da secretária, o círculo indica o monitor; já aproximado, uma moldura marca só o cartão a clicar (um em concreto) e depois só a barra da meta.

Textos e passos em `docs/data/feed_tutorial.json`.

## 10. Finais

Avaliados por esta ordem no fim da semana (ou ao terceiro aviso). Dependem do estado do bairro, dos avisos e **de o jogador ter olhado para a rua**.

| Final | Quando |
|---|---|
| **Despedido** | 3 avisos |
| **Bairro trancado** | 3 dos 5 a discutir ou a evitar alguém, ou protesto com a mercearia fechada |
| **Bairro adormecido** | 3 dos 5 em casa ou de cabeça baixa |
| **Equilíbrio raro** | bairro bem, sem avisos e pelo menos 20 s à janela depois dos estores |
| **Bairro vivo, app em perda** | bairro bem, com 1 ou 2 avisos |
| **Gentrificação silenciosa** | tudo o resto, incluindo cumprir as metas sem nunca olhar |

"Bairro bem": pelo menos 3 dos 5 sem sinais negativos e a Letra Viva a resistir. Depois da chamada do último dia mostra-se a praça como a semana a deixou, sem texto, e a seguir um cartão com o título, um texto e "Recomeçar" (`docs/data/feed_finals.json`).

Metas de tempo na app por dia: 5, 8, 8, 12 e 13 minutos (calibradas com jogador automático; falta playtest). Memes e desporto enviados pelo jogador prendem a pessoa durante mais vídeos.

## 11. Ferramentas e como se ligam ao sistema

| Objeto | Função |
|---|---|
| Telefone fixo | Chefe e colega. Toca e atende-se clicando nele. |
| Quadro de cortiça | Desde o início: o que cada vizinho gosta. Depois de abrir os estores: do que tem medo e o que o irrita. Clicar aproxima. |
| Monitor antigo (Central de Feeds) | Reações dos vizinhos e meta do dia. Depois dos estores: negócios e tensão, com o estado real da rua. Ver secção 4. Sem mapa: a rua vê-se pela janela. |
| Tablet e tabuleiro "Quem é quem" | O post a enviar, quem o recebe, quem está no telemóvel e a alavanca de envio. |
| Calendário e relógio digital | Dia e hora. Só decorativos. |
| Janela | Começa fechada. É onde se vê o efeito. |
| Impressora, carimbos, mesa de mistura | **Saem.** Não têm função neste modelo. |

**Navegação:** clicar numa ferramenta aproxima-a, e dá para passar direto de uma para outra. Esc, ou um clique fora de todas, volta à secretária (na rua só Esc).

## 12. Tom e arte

- **Tom:** humor seco, frases curtas. Tom de empresa simpática e vazia, nunca opressivo nem soviético.
- **Visual:** referência *Retro Story*. Sala quente e analógica (madeira, luz baixa) contra uma app limpa e fria no ecrã. Esse contraste conta a história.
- Art bible de uma página (paleta, tipografia, referências) fechada antes de qualquer UI.
- Cada ecrã: uma ideia principal e no máximo três elementos de texto.

## 13. O que a base técnica atual aproveita

- **Simulação:** estados, contágio, utilidade, rotinas e NavMesh ficam e passam a ser a razão do jogo funcionar.
- **Muda:** a entrega de posts passa a ser escolhida pelo jogador (hoje é automática). A cena precisa de 3 a 5 personagens legíveis, não 14 amontoados.
- **Refazer:** tutorial, UI toda, jornal, cortiça, cortes de câmara.
- **Escrever:** colega, Valente e os 5 vizinhos, cerca de 30 a 40 posts.

## 14. Riscos

- Escrita de posts e personagens é o trabalho mais pesado.
- Os 6 sinais visíveis têm de ser claros a 1 metro de câmara: precisa de animações ou ícones por pessoa.
- Equilibrar engagement contra dano para ninguém poder ganhar de olhos fechados.
- Playtest cedo, com alguém externo, no fim de cada semana.

## 15. Adiado (pinned, só depois de fechar o design e os posts)

- ~~Posts em vídeo~~ **Feito** (2026-11-08, a pedido do dono do projeto): 11 clips 2D animados em loop, com texto por cima. Ver `docs/DECISIONS.md`.
- **Art bible** de uma página (paleta, tipografia, referências *Retro Story*, UI da Central de Feeds).
- **Calibração dos dias** (metas, número de posts, duração). Só se faz com playtest real.

## 16. Em aberto

Decididas (2026-11-08, por delegação do dono do projeto):

- **Colega:** fica ambígua. Ajuda, mas tem medo de perder o emprego. O destino decide-se na escrita narrativa.
- **Misturar:** é o mesmo gesto de escolher quem recebe. Dar a uma pessoa um post de quem pensa diferente conta como misturar.
- **Limite de consciência:** o lixo existe e tem custo para o chefe (post descartado = menos tempo na app).
- **Mapa do bairro no CRT:** não há. O CRT é a Central de Feeds.

- **Nome da colega:** Sara.
- **História (2026-12-04):** o arco da v1 volta aos 5 dias (terreno da praça, livraria Letra Viva, assaltos, fundo). Cada dia tem 2 ou 3 posts fixos e os restantes sorteados; o Dr. Valente comenta. Depois do telefonema final vem o cartão da meta, com os avisos e o botão do dia seguinte; o botão traz o jornal do bairro (título e texto curto) sobre um fundo escuro, e um clique passa ao dia seguinte.
- **Posts:** lista completa de 45 em `docs/GDD_Posts.md`, com papéis (base, armadilha, ponte, pista, ruído).

Por decidir (só com o jogo a correr):

1. Calibração dos dias e duração por dia.
2. Quantos posts de fundo por minuto em cada feed, para ser legível.
