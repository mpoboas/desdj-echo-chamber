import {
  createIcons, ArrowLeft, Blinds, Brain, ChartNoAxesColumn, Clapperboard, CodeXml, Flame, Gamepad2, GitFork, House,
  Laptop, Maximize, Monitor, Play, TriangleAlert, UserRound, Waves,
} from 'lucide'

/** Replaces every [data-lucide] placeholder with its SVG; only the icons the site uses are bundled. */
export function renderIcons() {
  createIcons({
    icons: {
      ArrowLeft, Blinds, Brain, ChartNoAxesColumn, Clapperboard, CodeXml, Flame, Gamepad2, GitFork, House,
      Laptop, Maximize, Monitor, Play, TriangleAlert, UserRound, Waves,
    },
  })
}
