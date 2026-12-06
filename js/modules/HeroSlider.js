// Swiper v12 — versión FIJA a propósito (no @latest, no 14.0.6: esa versión
// no existe y ya causó un bug en otro proyecto). Se importa desde el
// bundle, que trae todos los módulos pre-registrados.
const SWIPER_BUNDLE_URL = 'https://cdn.jsdelivr.net/npm/swiper@12/swiper-bundle.min.mjs';

const heroSlider = async () => {
  const container = document.querySelector('.hero-swiper');
  if (!container) return;

  try {
    const { default: Swiper } = await import(SWIPER_BUNDLE_URL);
    const prefersReducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    // rewind (no loop): con effect:'fade' el modo loop rompe por el manejo
    // de clones — rewind da el mismo efecto de ciclo infinito sin ese bug.
    new Swiper(container, {
      rewind: true,
      effect: 'fade',
      fadeEffect: { crossFade: true },
      speed: prefersReducedMotion ? 0 : 900,
      autoplay: prefersReducedMotion ? false : { delay: 6000, disableOnInteraction: false },
      navigation: {
        prevEl: '.hero-swiper__prev',
        nextEl: '.hero-swiper__next',
      },
      pagination: {
        el: '.hero-swiper__pagination',
        clickable: true,
      },
      keyboard: { enabled: true },
      a11y: {
        prevSlideMessage: 'Diapositiva anterior',
        nextSlideMessage: 'Siguiente diapositiva',
        paginationBulletMessage: 'Ir a la diapositiva {{index}}',
      },
      grabCursor: true,
    });
  } catch (error) {
    container.classList.add('hero-swiper--fallback');
    console.error('No se pudo inicializar el hero slider:', error);
  }
};

export default heroSlider;
