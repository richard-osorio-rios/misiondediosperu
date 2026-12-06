// Menú móvil. El botón de cerrar vive fuera de <nav> (que es el que tiene
// el transform de apertura/cierre) para que su position:fixed se calcule
// contra la pantalla real y no contra un ancestro transformado.
const nav = () => {
  const header = document.getElementById('header');
  const menuToggle = document.getElementById('menuToggle');
  const menuClose = document.getElementById('menuClose');
  const navLinks = document.querySelectorAll('.nav__link');

  const openMenu = () => {
    header.classList.add('header--menu-open');
    menuToggle.setAttribute('aria-expanded', 'true');
  };

  const closeMenu = () => {
    header.classList.remove('header--menu-open');
    menuToggle.setAttribute('aria-expanded', 'false');
  };

  menuToggle.addEventListener('click', openMenu);
  menuClose.addEventListener('click', closeMenu);
  navLinks.forEach((link) => link.addEventListener('click', closeMenu));

  document.addEventListener('keydown', (event) => {
    if (event.key === 'Escape' && header.classList.contains('header--menu-open')) {
      closeMenu();
      menuToggle.focus();
    }
  });
};

export default nav;
