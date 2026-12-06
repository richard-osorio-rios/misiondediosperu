// Formulario de patrocinio: valida los campos en el navegador, pero
// TODAVÍA NO envía el mensaje a ningún lado — no hay backend de correo
// conectado. Por honestidad con quien lo llena (probablemente una empresa
// evaluando patrocinar), no se simula un "mensaje enviado" falso.
//
// TODO: conectar a un servicio de envío de correos (ej. Formspree, EmailJS
// o un backend propio) y reemplazar el bloque de abajo por el envío real.
const patrocinarForm = () => {
  const form = document.getElementById('formPatrocinar');
  if (!form) return;

  const feedback = document.getElementById('patrocinarFeedback');
  const submitButton = form.querySelector('button[type="submit"]');

  form.addEventListener('submit', (event) => {
    event.preventDefault();

    if (!form.checkValidity()) {
      form.reportValidity();
      return;
    }

    const data = Object.fromEntries(new FormData(form).entries());

    // TODO: reemplazar este bloque por el envío real (fetch a Formspree /
    // EmailJS / backend propio) cuando esté disponible. Mientras tanto,
    // dejamos los datos en consola para quien revise el sitio en desarrollo.
    console.info('Formulario de patrocinio (aún no se envía a ningún servidor):', data);

    feedback.textContent =
      'Por ahora este formulario todavía no envía correos automáticamente. ' +
      'Mientras lo conectamos, copia estos datos y escríbenos directamente ' +
      'por WhatsApp o correo (ver sección de Contacto) — con gusto te respondemos.';
    feedback.classList.remove('d-none', 'form-feedback--error');

    submitButton.disabled = true;
    setTimeout(() => {
      submitButton.disabled = false;
    }, 800);
  });
};

export default patrocinarForm;
