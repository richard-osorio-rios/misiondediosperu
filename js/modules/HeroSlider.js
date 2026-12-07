// Swiper v12 — se importa desde el bundle, que trae todos los módulos
// pre-registrados. Nota: "@12" acepta cualquier 12.x (no es una versión
// exacta). Se resolverá sirviéndolo localmente en la versión Next.js.
const SWIPER_BUNDLE_URL = 'https://cdn.jsdelivr.net/npm/swiper@12/swiper-bundle.min.mjs';

const heroSlider = async () => {
  const container = document.querySelector('.hero-swiper');
  if (!container) return;

  const pauseButton = container.querySelector('.hero-swiper__pause');

  try {
    const { default: Swiper } = await import(SWIPER_BUNDLE_URL);
    const prefersReducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    // rewind (no loop): con effect:'fade' el modo loop rompe por el manejo
    // de clones — rewind da el mismo efecto de ciclo infinito sin ese bug.
    const swiper = new Swiper(container, {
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

    // Botón de pausa (WCAG 2.2.2): solo tiene sentido si hay autoplay.
    if (pauseButton && !prefersReducedMotion) {
      const icono = pauseButton.querySelector('i');
      const texto = pauseButton.querySelector('.sr-visually-hidden');

      // Se cambia el texto del botón (no aria-pressed): combinar ambos hace
      // que el lector de pantalla anuncie un estado contradictorio.
      const pintar = (pausado) => {
        icono.className = pausado ? 'bi bi-play-fill' : 'bi bi-pause-fill';
        texto.textContent = pausado ? 'Reanudar carrusel' : 'Pausar carrusel';
      };

      pauseButton.addEventListener('click', () => {
        const pausar = swiper.autoplay.running;
        if (pausar) swiper.autoplay.stop();
        else swiper.autoplay.start();
        pintar(pausar);
      });

      pintar(false);
      pauseButton.hidden = false;
    }
  } catch (error) {
    // Sin Swiper: se muestra solo la primera foto (ver .hero-swiper--fallback).
    container.classList.add('hero-swiper--fallback');
    console.error('No se pudo inicializar el hero slider:', error);
  }
};

export default heroSlider;
