# Echo Chamber website

Showcase site for Echo Chamber, with a playable web build. Vite, Tailwind CSS v4, i18next (PT-PT by default, EN switch), PhotoSwipe, Lucide and Fontsource.
Texts live in `src/i18n.js`. The hero is a live three.js model of the game street (`src/diorama.js`). The block comes from Unity:
`Echo Chamber/Export Website Diorama` writes `public/diorama/street.glb` and `signs.json`; cars and characters are the game's GLB models,
animated on the page. `public/media/hero-street.webp` is the still fallback.

## Run locally

```bash
npm install
npm run dev
```

## Update the web build

1. In Unity (Web Build Support module installed): `Echo Chamber/Build/Web`, or in batchmode:
   `Unity -batchmode -quit -projectPath . -executeMethod EchoChamber.Editor.BuildScript.BuildWeb`
2. Copy `Builds/Web/Build` and `Builds/Web/StreamingAssets` into `website/public/play/`.

The build uses Gzip with decompression fallback, so it runs on any static host without special headers.
WebGL can't play `VideoClip` assets: the game videos are copied to StreamingAssets and played by URL (`VideoClipSource`).

## Deploy (Netlify)

Import the repository in Netlify and pick the `website` branch. `netlify.toml` at the repository root sets
base `website`, command `npm ci && npm run build` and publish `dist`.
