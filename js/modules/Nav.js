// Menú móvil accesible.
// - El botón de cerrar vive fuera de <nav> (que es el que tiene el transform
//   de apertura/cierre) para que su position:fixed se calcule contra la
//   pantalla y no contra un ancestro transformado.
// - Al abrir: bloquea el scroll del fondo, deja inertes <main> y <footer>
//   y mantiene el foco dentro del menú (Tab / Shift+Tab dan la vuelta).
// - Al cerrar: devuelve el foco al botón que abrió el menú.
// - Con el menú cerrado los enlaces no son navegables (visibility:hidden en CSS).
const nav = () => {
  const header = document.getElementById('header');
  const menuToggle = document.getElementById('menuToggle');
  const menuClose = document.getElementById('menuClose');
  if (!header || !menuToggle || !menuClose) return;

  const navLinks = [...header.querySelectorAll('.nav__link')];
  const fondo = [document.querySelector('main'), document.querySelector('footer')].filter(Boolean);
  const enfocables = [...navLinks, menuClose];
  const escritorio = window.matchMedia('(min-width: 768px)');

  const estaAbierto = () => header.classList.contains('header--menu-open');

  const openMenu = () => {
    header.classList.add('header--menu-open');
    document.documentElement.classList.add('menu-abierto');
    menuToggle.setAttribute('aria-expanded', 'true');
    fondo.forEach((el) => { el.inert = true; });
    navLinks[0]?.focus();
  };

  const closeMenu = ({ devolverFoco = true } = {}) => {
    if (!estaAbierto()) return;
    header.classList.remove('header--menu-open');
    document.documentElement.classList.remove('menu-abierto');
    menuToggle.setAttribute('aria-expanded', 'false');
    fondo.forEach((el) => { el.inert = false; });
    if (devolverFoco) menuToggle.focus();
  };

  menuToggle.addEventListener('click', openMenu);
  menuClose.addEventListener('click', () => closeMenu());
  // Al elegir un enlace no devolvemos el foco al botón: el navegador debe
  // llevarlo a la sección de destino.
  navLinks.forEach((link) => link.addEventListener('click', () => closeMenu({ devolverFoco: false })));

  document.addEventListener('keydown', (event) => {
    if (!estaAbierto()) return;

    if (event.key === 'Escape') {
      closeMenu();
      return;
    }

    // Foco atrapado: Tab en el último salta al primero y viceversa.
    if (event.key === 'Tab') {
      const primero = enfocables[0];
      const ultimo = enfocables[enfocables.length - 1];
      if (event.shiftKey && document.activeElement === primero) {
        event.preventDefault();
        ultimo.focus();
      } else if (!event.shiftKey && document.activeElement === ultimo) {
        event.preventDefault();
        primero.focus();
      } else if (!enfocables.includes(document.activeElement)) {
        event.preventDefault();
        primero.focus();
      }
    }
  });

  // Si la ventana pasa a tamaño escritorio con el menú abierto, se cierra
  // para no dejar el scroll bloqueado ni el contenido inerte.
  escritorio.addEventListener('change', (e) => {
    if (e.matches) closeMenu({ devolverFoco: false });
  });
};

export default nav;
