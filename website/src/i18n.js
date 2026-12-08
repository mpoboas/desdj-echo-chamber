import i18next from 'i18next'

// PT-PT by default; the choice is kept in localStorage. Elements use data-i18n (text),
// data-i18n-html (text with inline tags) and data-i18n-attr="attr:key;attr:key".
const resources = {
  pt: {
    translation: {
      meta: {
        title: 'Echo Chamber: um jogo sobre o feed que constróis',
        playTitle: 'Jogar Echo Chamber',
      },
      nav: { about: 'Sobre', trailer: 'Trailer', screens: 'Imagens', system: 'O sistema', download: 'Download', play: 'Jogar' },
      hero: {
        title: 'Tu decides o que cada vizinho vê.',
        play: 'Jogar no browser',
        trailer: 'Ver trailer',
        chip1: '+12 min de ecrã',
        chip2: 'Dona Rosa ficou em casa',
        imgAlt: 'A rua e a praça do bairro, em 3D',
      },
      facts: { days: 'dias de trabalho', neighbours: 'vizinhos com IA', posts: 'publicações', endings: 'finais' },
      about: {
        tag: 'Sobre',
        title: 'Ninguém te diz o que é o jogo.',
        body: 'Nenhum ecrã explica o sistema. Vês publicações, telemóveis e uma rua, e o resto descobres tu.',
        p1t: 'Cada publicação vai para alguém',
        p1: 'Nunca para um público: um nome, uma cara, um vizinho que vais ver na rua.',
        p2t: 'O que prende é o que magoa',
        p2: 'As publicações inflamadas dão mais tempo de ecrã. Também são as que fazem mais estragos.',
        p3t: 'A rua diz a verdade',
        p3: 'A empresa só mostra minutos na app. A janela mostra o que o feed fez.',
      },
      trailer: { tag: 'Trailer', title: '30 segundos na cave' },
      screens: {
        tag: 'Imagens',
        title: 'Uma mesa, um telemóvel e uma janela',
        body: 'Cada interface é um objeto da mesa: o tablet, o quadro "Quem é quem", um monitor antigo com o feed de toda a gente, o quadro de cortiça e a persiana.',
        s1: 'Menu principal',
        s2: 'Dia 1: a Sara explica como funciona',
        s3: 'O tablet e o quadro "Quem é quem"',
        s4: 'A Central de Feeds: o scroll de toda a gente',
        s5: 'A mesa no dia 3',
        s6: 'O quadro de cortiça: o que cada vizinho gosta e teme',
        s7: 'A praça, vista da janela',
        s8: 'Um final: um bairro fechado em casa',
      },
      system: {
        tag: 'O sistema invisível',
        title: 'Um algoritmo que tu corres, uma rua que responde',
        body: 'Cada vizinho tem traços escondidos (agressividade, bolha, isolamento, apatia, stress) que nunca vês como números. As tuas publicações empurram-nos e a rua mostra o resultado no comportamento: alguém fica em casa, anda de cabeça baixa, discute na praça, ou a livraria fecha.',
        b1: '<b>IA de utilidade:</b> cada vizinho pontua para onde ir a seguir (casa, café, mercearia, livraria, praça) a partir do seu estado.',
        b2: '<b>Contágio social:</b> quem está perto partilha stress, desconfiança e pertença. Um vizinho agarrado ao telemóvel não é afetado: o feed isola, literalmente.',
        b3: '<b>Grafos do Unity Behavior</b> controlam o ciclo de vida de cada um, sobre uma simulação determinística com semente.',
        b4: '<b>Visualização de dados</b> no mundo: a Central de Feeds, as barras do bairro, o quadro de cortiça e a vista final da praça.',
        img1: 'Painel de demonstração da IA',
        img2: 'A rua no dia 3',
      },
      gameplay: { tag: 'Gameplay', title: 'Três minutos de um dia de trabalho' },
      download: {
        title: 'Começa o teu primeiro dia',
        body: 'Joga no browser, ou descarrega o build para uma experiência mais fluida.',
        play: 'Jogar no browser',
        source: 'Código',
      },
      credits: {
        team: 'Equipa',
        miguel: 'Design, simulação, IA, mesa e rua',
        guilherme: 'UI, retratos, logótipo e arte da interface',
        built: 'Feito com',
        assets: 'Assets',
        assetsBody: 'Modelos 3D de Kenney, KayKit e pmndrs (licenças gratuitas). Vídeos, imagens e som feitos pela equipa.',
      },
      footer: 'SISTEMAS INVISÍVEIS · DESDJ · ISEP · 2026',
      play: {
        back: 'Voltar',
        fullscreen: 'Ecrã inteiro',
        mobile1: 'O Echo Chamber foi feito para browser de computador, com rato.',
        mobile2: 'Pode não correr em telemóveis ou tablets. Podes tentar na mesma, ou ver o trailer.',
        loading: 'A carregar a cave…',
        opening: 'A abrir a persiana…',
        failed: 'Não foi possível iniciar o jogo neste browser.',
        missing: 'Ficheiros do jogo não encontrados.',
        hint: 'Só rato · Esc volta à mesa e abre o menu de pausa · com som',
        note: 'O jogo está em português.',
      },
    },
  },
  en: {
    translation: {
      meta: {
        title: 'Echo Chamber: a game about the feed you build',
        playTitle: 'Play Echo Chamber',
      },
      nav: { about: 'About', trailer: 'Trailer', screens: 'Screens', system: 'The system', download: 'Download', play: 'Play' },
      hero: {
        title: 'You decide what every neighbour sees.',
        play: 'Play in browser',
        trailer: 'Watch trailer',
        chip1: '+12 min screen time',
        chip2: 'Dona Rosa stayed home',
        imgAlt: 'The street and the square of the neighbourhood, in 3D',
      },
      facts: { days: 'working days', neighbours: 'neighbours with an AI', posts: 'posts to send', endings: 'endings' },
      about: {
        tag: 'About',
        title: 'Nobody tells you what the game is.',
        body: 'No screen explains the system. You see posts, phones and a street, and you work out the rest.',
        p1t: 'Every post goes to someone',
        p1: 'Never an audience: a name, a face, a neighbour you will meet on the street.',
        p2t: 'What hooks is what hurts',
        p2: 'Inflamed posts give the most screen time. They also do the most damage.',
        p3t: 'The street tells the truth',
        p3: 'The company only shows minutes in the app. The window shows what the feed did.',
      },
      trailer: { tag: 'Trailer', title: '30 seconds in the basement' },
      screens: {
        tag: 'Screens',
        title: 'A desk, a phone and a window',
        body: 'Every interface is an object on the desk: the tablet, the "Who is who" board, an old monitor with everyone\'s feed, the cork board and the blinds.',
        s1: 'Main menu',
        s2: 'Day 1: Sara shows you the ropes',
        s3: 'The tablet and the "Who is who" board',
        s4: 'The Feed Central: everyone\'s doomscroll',
        s5: 'The desk on day 3',
        s6: 'The cork board: what each neighbour likes and fears',
        s7: 'The square, seen from the window',
        s8: 'An ending: a locked-down neighbourhood',
      },
      system: {
        tag: 'The invisible system',
        title: 'An algorithm you run, a street that answers',
        body: 'Each neighbour has hidden traits (aggressiveness, bubble, isolation, apathy, stress) that you never see as numbers. Your posts push them; the street shows the result in behaviour: someone stays home, walks with their head down, argues in the square, or the bookshop closes.',
        b1: '<b>Utility AI:</b> every neighbour scores where to go next (home, café, grocery, bookshop, square) from their state.',
        b2: '<b>Social contagion:</b> people near each other share stress, distrust and belonging. A neighbour on the phone is not affected: the feed isolates, literally.',
        b3: '<b>Unity Behavior graphs</b> drive each life cycle, on top of a deterministic, seeded simulation.',
        b4: '<b>Data visualisation</b> in the world: the Feed Central, neighbourhood bars, the cork board and the final view of the square.',
        img1: 'AI demo panel',
        img2: 'The street on day 3',
      },
      gameplay: { tag: 'Gameplay', title: 'Three minutes of a working day' },
      download: {
        title: 'Start your first day',
        body: 'Play it in the browser, or download the build for a smoother run.',
        play: 'Play in browser',
        source: 'Source',
      },
      credits: {
        team: 'Team',
        miguel: 'Design, simulation, AI, desk and street',
        guilherme: 'UI, portraits, logo and interface art',
        built: 'Built with',
        assets: 'Assets',
        assetsBody: '3D models by Kenney, KayKit and pmndrs (free licences). Videos, images and sound made by the team.',
      },
      footer: 'INVISIBLE SYSTEMS · DESDJ · ISEP · 2026',
      play: {
        back: 'Back',
        fullscreen: 'Fullscreen',
        mobile1: 'Echo Chamber is made for a desktop browser with a mouse.',
        mobile2: 'It may not run on phones or tablets. You can still try, or watch the trailer instead.',
        loading: 'Loading the basement…',
        opening: 'Opening the blinds…',
        failed: 'Could not start the game in this browser.',
        missing: 'Game files not found.',
        hint: 'Mouse only · Esc returns to the desk and opens the pause menu · sound on',
        note: 'The game itself is in Portuguese.',
      },
    },
  },
}

const KEY = 'echo-lang'

function apply() {
  const t = i18next.t.bind(i18next)
  document.documentElement.lang = i18next.language === 'pt' ? 'pt-PT' : 'en'
  document.querySelectorAll('[data-i18n]').forEach((el) => (el.textContent = t(el.dataset.i18n)))
  document.querySelectorAll('[data-i18n-html]').forEach((el) => (el.innerHTML = t(el.dataset.i18nHtml)))
  document.querySelectorAll('[data-i18n-attr]').forEach((el) => {
    el.dataset.i18nAttr.split(';').forEach((pair) => {
      const [attr, key] = pair.split(':')
      el.setAttribute(attr, t(key))
    })
  })
  document.querySelectorAll('[data-lang]').forEach((b) => b.setAttribute('aria-pressed', String(b.dataset.lang === i18next.language)))
}

export function initI18n() {
  i18next.init({ lng: localStorage.getItem(KEY) || 'pt', fallbackLng: 'pt', resources })
  apply()
  document.querySelectorAll('[data-lang]').forEach((b) =>
    b.addEventListener('click', () => {
      localStorage.setItem(KEY, b.dataset.lang)
      i18next.changeLanguage(b.dataset.lang).then(apply)
    }),
  )
  return i18next
}

export const t = (key) => i18next.t(key)
export const onLanguageChange = (fn) => i18next.on('languageChanged', fn)
