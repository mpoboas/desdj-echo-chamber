import { renderIcons } from './icons.js'
import { initI18n, t } from './i18n.js'

initI18n()
renderIcons()

// Unity web build, copied from Builds/Web into public/play (see website/README.md).
const BUILD = '/play/Build'
const NAME = 'Web'

const canvas = document.getElementById('unity-canvas')
const loader = document.getElementById('loader')
const bar = document.getElementById('bar')
const status = document.getElementById('status')
const fullscreen = document.getElementById('fullscreen')

if (/iPhone|iPad|iPod|Android/i.test(navigator.userAgent)) {
  document.getElementById('mobile-warning').classList.remove('hidden')
}

const script = document.createElement('script')
script.src = `${BUILD}/${NAME}.loader.js`
script.onload = () => {
  window
    .createUnityInstance(
      canvas,
      {
        dataUrl: `${BUILD}/${NAME}.data.unityweb`,
        frameworkUrl: `${BUILD}/${NAME}.framework.js.unityweb`,
        codeUrl: `${BUILD}/${NAME}.wasm.unityweb`,
        streamingAssetsUrl: '/play/StreamingAssets',
        companyName: 'DESDJ ISEP',
        productName: 'Echo Chamber',
        productVersion: '1.0.0',
      },
      (progress) => {
        bar.style.width = `${Math.round(progress * 100)}%`
        if (progress >= 0.9) status.textContent = t('play.opening')
      },
    )
    .then((instance) => {
      loader.remove()
      fullscreen.disabled = false
      fullscreen.addEventListener('click', () => instance.SetFullscreen(1))
      canvas.focus()
    })
    .catch((err) => {
      status.textContent = t('play.failed')
      console.error(err)
    })
}
script.onerror = () => {
  status.textContent = t('play.missing')
}
document.body.appendChild(script)
