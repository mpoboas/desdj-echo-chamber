import 'photoswipe/style.css'
import PhotoSwipeLightbox from 'photoswipe/lightbox'
import { renderIcons } from './icons.js'
import { initI18n, t } from './i18n.js'

const shots = [
  ['fig09_menu', 's1'],
  ['fig10_sara_tutorial', 's2'],
  ['fig01_tablet_tabuleiro', 's3'],
  ['fig05_central_feeds', 's4'],
  ['fig08_desk_day3', 's5'],
  ['fig06_cortica', 's6'],
  ['fig07_rua', 's7'],
  ['fig03_final_trancado', 's8'],
]

// Captions are filled by i18n (data-i18n / data-i18n-attr), so they follow the language switch.
const gallery = document.getElementById('gallery')
gallery.innerHTML = shots
  .map(
    ([file, key]) => `
    <a href="/media/shots/${file}.jpg" data-pswp-width="1400" data-pswp-height="787" data-i18n-attr="data-caption:screens.${key}"
       class="group frame block transition hover:-translate-y-1">
      <img src="/media/shots/${file}.jpg" data-i18n-attr="alt:screens.${key}" loading="lazy" class="aspect-video w-full object-cover transition group-hover:scale-[1.03]" />
      <span class="block bg-cocoa px-4 py-2 text-sm font-semibold text-cream" data-i18n="screens.${key}"></span>
    </a>`,
  )
  .join('')

initI18n()

const lightbox = new PhotoSwipeLightbox({
  gallery: '#gallery',
  children: 'a',
  bgOpacity: 0.92,
  pswpModule: () => import('photoswipe'),
})
lightbox.on('uiRegister', () => {
  lightbox.pswp.ui.registerElement({
    name: 'caption',
    order: 9,
    isButton: false,
    appendTo: 'root',
    onInit: (el, pswp) => {
      el.className = 'absolute bottom-6 left-1/2 -translate-x-1/2 rounded bg-cocoa/90 px-4 py-2 font-semibold text-cream'
      pswp.on('change', () => {
        el.textContent = pswp.currSlide.data.element?.dataset.caption ?? ''
      })
    },
  })
})
lightbox.init()

renderIcons()

// Live 3D street in the hero; it fades in once loaded. Without WebGL the still render is shown instead.
const diorama = document.getElementById('diorama')
import('./diorama.js')
  .then(({ mountDiorama }) => mountDiorama(diorama))
  .catch((err) => {
    console.warn('Diorama unavailable, showing the still image.', err)
    diorama.querySelector('canvas')?.remove()
    diorama.insertAdjacentHTML('beforeend', `<img src="/media/hero-street.webp" alt="${t('hero.imgAlt')}" class="absolute inset-0 h-full w-full object-contain" />`)
  })
