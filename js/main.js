import nav from './modules/Nav.js';
import heroSlider from './modules/HeroSlider.js';
import patrocinarForm from './modules/PatrocinarForm.js';

function mostrarAniosDeTrayectoria() {
  const el = document.getElementById('statAnios');
  if (!el) return;

  const ANIO_FUNDACION = 2011; // dato real, confirmado en el brief del proyecto
  const anios = new Date().getFullYear() - ANIO_FUNDACION;
  el.textContent = anios;
}

document.addEventListener('DOMContentLoaded', () => {
  nav();
  heroSlider();
  patrocinarForm();
  mostrarAniosDeTrayectoria();
});
