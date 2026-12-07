import nav from './modules/Nav.js';
import heroSlider from './modules/HeroSlider.js';
import patrocinarForm from './modules/PatrocinarForm.js';
import { whatsappConfigurado, whatsappLegible, whatsappUrl } from './config.js';

// Tarjeta de contacto: con el número configurado, el aviso "CONFIRMAR" se
// reemplaza por un enlace que abre el chat de WhatsApp.
function mostrarContactoWhatsapp() {
  const el = document.getElementById('contactoWhatsapp');
  if (!el || !whatsappConfigurado()) return;

  const enlace = document.createElement('a');
  enlace.href = whatsappUrl('Hola, Misión de Dios Perú. Quisiera más información.');
  enlace.target = '_blank';
  enlace.rel = 'noopener noreferrer';
  enlace.textContent = whatsappLegible();
  el.replaceChildren(enlace);
}

function mostrarAniosDeTrayectoria() {
  const el = document.getElementById('statAnios');
  if (!el) return;

  const ANIO_FUNDACION = 2011; // dato real, confirmado en el brief del proyecto
  const anios = new Date().getFullYear() - ANIO_FUNDACION;
  el.textContent = anios;
}

// Cada módulo se inicia de forma aislada: si uno falla, los demás siguen
// funcionando (antes, un error en el menú dejaba sin carrusel ni formulario).
const iniciar = (nombre, fn) => {
  try {
    const resultado = fn();
    // heroSlider es async: capturamos también sus errores.
    if (resultado instanceof Promise) {
      resultado.catch((error) => console.error(`Error en ${nombre}:`, error));
    }
  } catch (error) {
    console.error(`Error en ${nombre}:`, error);
  }
};

document.addEventListener('DOMContentLoaded', () => {
  iniciar('menú', nav);
  iniciar('carrusel', heroSlider);
  iniciar('formulario', patrocinarForm);
  iniciar('contacto WhatsApp', mostrarContactoWhatsapp);
  iniciar('años de trayectoria', mostrarAniosDeTrayectoria);
});
